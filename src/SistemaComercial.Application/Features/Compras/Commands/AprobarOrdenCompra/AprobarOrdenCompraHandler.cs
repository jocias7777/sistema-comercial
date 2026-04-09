using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.AprobarOrdenCompra;

public class AprobarOrdenCompraHandler : IRequestHandler<AprobarOrdenCompraCommand, Result>
{
    private readonly IAppDbContext _db;

    public AprobarOrdenCompraHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(AprobarOrdenCompraCommand cmd, CancellationToken ct)
    {
        var orden = await _db.OrdenesCompra.FindAsync(new object[] { cmd.OrdenCompraId }, ct);
        if (orden is null) return Result.Fail("Orden no encontrada.");
        if (orden.Estado != EstadoOC.Pendiente)
            return Result.Fail("Solo se pueden aprobar órdenes en estado Pendiente.");

        orden.Estado = EstadoOC.Aprobada;
        orden.AprobadoPorId = cmd.AprobadoPorId;
        orden.FechaAprobacion = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
