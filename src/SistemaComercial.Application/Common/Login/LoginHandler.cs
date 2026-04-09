using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
{
    private readonly IAppDbContext _db;
    private readonly IConfiguration _config;

    public LoginHandler(IAppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<Result<LoginResponseDto>> Handle(LoginCommand cmd, CancellationToken ct)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Rol)
            .Include(u => u.Sucursal)
            .FirstOrDefaultAsync(u => u.Username == cmd.Username, ct);

        if (usuario is null)
            return Result<LoginResponseDto>.Fail("Credenciales inválidas.");

        if (!usuario.Activo)
            return Result<LoginResponseDto>.Fail("Usuario bloqueado. Contacte al administrador.");

        if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta > DateTime.UtcNow)
            return Result<LoginResponseDto>.Fail("Usuario bloqueado temporalmente. Intente más tarde.");

        if (!BCrypt.Net.BCrypt.Verify(cmd.Password, usuario.PasswordHash))
        {
            usuario.IntentosLogin++;
            if (usuario.IntentosLogin >= 5)
                usuario.BloqueadoHasta = DateTime.UtcNow.AddMinutes(15);

            await _db.SaveChangesAsync(ct);
            return Result<LoginResponseDto>.Fail("Credenciales inválidas.");
        }

        // Reset intentos
        usuario.IntentosLogin = 0;
        usuario.BloqueadoHasta = null;
        usuario.UltimoAcceso = DateTime.UtcNow;

        // Generar tokens
        var (token, expiry) = GenerarJwt(usuario);
        var refreshToken = GenerarRefreshToken();

        usuario.RefreshToken = refreshToken;
        usuario.RefreshTokenExpiry = DateTime.UtcNow.AddDays(
            int.Parse(_config["JwtSettings:RefreshTokenExpiryDays"] ?? "7"));

        await _db.SaveChangesAsync(ct);

        return Result<LoginResponseDto>.Ok(new LoginResponseDto
        {
            Token = token,
            RefreshToken = refreshToken,
            TokenExpiry = expiry,
            Usuario = new UsuarioDto
            {
                Id = usuario.Id,
                Nombre = usuario.Nombre,
                Apellido = usuario.Apellido,
                Email = usuario.Email,
                Username = usuario.Username,
                RolId = usuario.RolId,
                RolNombre = usuario.Rol.Nombre,
                SucursalId = usuario.SucursalId,
                SucursalNombre = usuario.Sucursal?.Nombre,
                Activo = usuario.Activo,
                UltimoAcceso = usuario.UltimoAcceso
            }
        });
    }

    private (string token, DateTime expiry) GenerarJwt(Domain.Entities.Seguridad.Usuario usuario)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = DateTime.UtcNow.AddMinutes(
            int.Parse(_config["JwtSettings:ExpiryMinutes"] ?? "60"));

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Username),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Rol.Nombre),
            new Claim("SucursalId", usuario.SucursalId?.ToString() ?? ""),
            new Claim("NombreCompleto", $"{usuario.Nombre} {usuario.Apellido}")
        };

        var token = new JwtSecurityToken(
            issuer: _config["JwtSettings:Issuer"],
            audience: _config["JwtSettings:Audience"],
            claims: claims,
            expires: expiry,
            signingCredentials: creds
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiry);
    }

    private static string GenerarRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}