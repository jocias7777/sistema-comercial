using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.UpdateUsuario;

public class UpdateUsuarioHandler : IRequestHandler<UpdateUsuarioCommand, Result>
{
    private readonly IAppDbContext _db;

    public UpdateUsuarioHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(UpdateUsuarioCommand cmd, CancellationToken ct)
    {
        var usuario = await _db.Usuarios.FindAsync(new object[] { cmd.Id }, ct);
        if (usuario is null)
            return Result.Fail("Usuario no encontrado.");

        if (await _db.Usuarios.AnyAsync(u => u.Email == cmd.Email && u.Id != cmd.Id, ct))
            return Result.Fail("Ya existe otro usuario con ese email.");

        if (await _db.Roles.FindAsync(new object[] { cmd.RolId }, ct) is null)
            return Result.Fail("Rol no encontrado.");

        usuario.Nombre = cmd.Nombre;
        usuario.Apellido = cmd.Apellido;
        usuario.Email = cmd.Email;
        usuario.RolId = cmd.RolId;
        usuario.SucursalId = cmd.SucursalId;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}