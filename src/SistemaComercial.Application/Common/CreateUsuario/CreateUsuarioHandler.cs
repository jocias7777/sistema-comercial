using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Domain.Entities.Seguridad;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.CreateUsuario;

public class CreateUsuarioHandler : IRequestHandler<CreateUsuarioCommand, Result<UsuarioDto>>
{
    private readonly IAppDbContext _db;

    public CreateUsuarioHandler(IAppDbContext db) => _db = db;

    public async Task<Result<UsuarioDto>> Handle(CreateUsuarioCommand cmd, CancellationToken ct)
    {
        if (await _db.Usuarios.AnyAsync(u => u.Email == cmd.Email, ct))
            return Result<UsuarioDto>.Fail("Ya existe un usuario con ese email.");

        if (await _db.Usuarios.AnyAsync(u => u.Username == cmd.Username, ct))
            return Result<UsuarioDto>.Fail("Ya existe un usuario con ese username.");

        var rol = await _db.Roles.FindAsync(new object[] { cmd.RolId }, ct);
        if (rol is null)
            return Result<UsuarioDto>.Fail("Rol no encontrado.");

        var usuario = new Usuario
        {
            Nombre = cmd.Nombre,
            Apellido = cmd.Apellido,
            Email = cmd.Email,
            Username = cmd.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(cmd.Password),
            RolId = cmd.RolId,
            SucursalId = cmd.SucursalId,
            Activo = true
        };

        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync(ct);

        return Result<UsuarioDto>.Ok(new UsuarioDto
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Apellido = usuario.Apellido,
            Email = usuario.Email,
            Username = usuario.Username,
            RolId = usuario.RolId,
            RolNombre = rol.Nombre,
            SucursalId = usuario.SucursalId,
            Activo = usuario.Activo,
            CreatedAt = usuario.CreatedAt
        });
    }
}