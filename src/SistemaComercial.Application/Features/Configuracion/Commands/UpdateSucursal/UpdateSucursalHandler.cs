using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.UpdateSucursal;

public class UpdateSucursalHandler : IRequestHandler<UpdateSucursalCommand, Result>
{
    private readonly IAppDbContext _db;

    public UpdateSucursalHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(UpdateSucursalCommand cmd, CancellationToken ct)
    {
        var sucursal = await _db.Sucursales.FindAsync(new object[] { cmd.Id }, ct);

        if (sucursal is null)
            return Result.Fail("Sucursal no encontrada.");

        var codigoExiste = await _db.Sucursales
            .AnyAsync(s => s.Codigo == cmd.Codigo && s.Id != cmd.Id, ct);

        if (codigoExiste)
            return Result.Fail($"Ya existe otra sucursal con el código '{cmd.Codigo}'.");

        sucursal.Nombre = cmd.Nombre;
        sucursal.Codigo = cmd.Codigo.ToUpper();
        sucursal.Direccion = cmd.Direccion;
        sucursal.Telefono = cmd.Telefono;
        sucursal.EsPrincipal = cmd.EsPrincipal;
        sucursal.Activa = cmd.Activa;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}