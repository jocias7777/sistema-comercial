using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.ToggleUsuarioActivo;

public class ToggleUsuarioActivoHandler : IRequestHandler<ToggleUsuarioActivoCommand, Result>
{
    private readonly IAppDbContext _db;

    public ToggleUsuarioActivoHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(ToggleUsuarioActivoCommand cmd, CancellationToken ct)
    {
        var usuario = await _db.Usuarios.FindAsync(new object[] { cmd.Id }, ct);
        if (usuario is null)
            return Result.Fail("Usuario no encontrado.");

        usuario.Activo = !usuario.Activo;
        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}