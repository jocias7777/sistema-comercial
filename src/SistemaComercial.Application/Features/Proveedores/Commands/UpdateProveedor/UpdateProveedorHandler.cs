using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Proveedores.Commands.UpdateProveedor;

public class UpdateProveedorHandler : IRequestHandler<UpdateProveedorCommand, Result>
{
    private readonly IAppDbContext _db;

    public UpdateProveedorHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(UpdateProveedorCommand cmd, CancellationToken ct)
    {
        var proveedor = await _db.Proveedores.FindAsync(new object[] { cmd.Id }, ct);
        if (proveedor is null) return Result.Fail("Proveedor no encontrado.");

        proveedor.Nombre = cmd.Nombre;
        proveedor.RazonSocial = cmd.RazonSocial;
        proveedor.Email = cmd.Email;
        proveedor.Telefono = cmd.Telefono;
        proveedor.Contacto = cmd.Contacto;
        proveedor.DiasCredito = cmd.DiasCredito;
        proveedor.CondicionesPago = cmd.CondicionesPago;
        proveedor.Activo = cmd.Activo;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
