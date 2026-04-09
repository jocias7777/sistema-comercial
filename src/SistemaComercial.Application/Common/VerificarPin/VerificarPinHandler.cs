using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.VerificarPin;

public class VerificarPinHandler : IRequestHandler<VerificarPinCommand, Result<VerificarPinResponseDto>>
{
    private readonly IAppDbContext _db;

    public VerificarPinHandler(IAppDbContext db) => _db = db;

    public async Task<Result<VerificarPinResponseDto>> Handle(VerificarPinCommand cmd, CancellationToken ct)
    {
        var pinHash = BCrypt.Net.BCrypt.HashPassword(cmd.Pin);

        var supervisor = await _db.Usuarios
            .Include(u => u.Rol)
            .Where(u => u.Activo && u.PIN != null &&
                        (u.Rol.Nombre == "SuperAdmin" ||
                         u.Rol.Nombre == "Admin" ||
                         u.Rol.Nombre == "Gerente"))
            .ToListAsync(ct);

        var autorizado = supervisor.FirstOrDefault(u =>
            u.PIN != null && BCrypt.Net.BCrypt.Verify(cmd.Pin, u.PIN));

        if (autorizado is null)
            return Result<VerificarPinResponseDto>.Ok(new VerificarPinResponseDto
            {
                Autorizado = false,
                Mensaje = "PIN incorrecto o sin autorización."
            });

        return Result<VerificarPinResponseDto>.Ok(new VerificarPinResponseDto
        {
            Autorizado = true,
            AutorizadoPor = $"{autorizado.Nombre} {autorizado.Apellido}",
            Mensaje = $"Autorizado por {autorizado.Nombre} {autorizado.Apellido}"
        });
    }
}