using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.AnularOrdenCompra;

public class AnularOrdenCompraHandler : IRequestHandler<AnularOrdenCompraCommand, Result>
{
    private readonly IAppDbContext _db;

    public AnularOrdenCompraHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(AnularOrdenCompraCommand cmd, CancellationToken ct)
    {
        var orden = await _db.OrdenesCompra.FindAsync(new object[] { cmd.OrdenCompraId }, ct);
        if (orden is null) return Result.Fail("Orden no encontrada.");

        if (orden.Estado == EstadoOC.Completada)
            return Result.Fail("No se puede anular una orden completada.");
        if (orden.Estado == EstadoOC.Anulada)
            return Result.Fail("La orden ya está anulada.");

        orden.Estado = EstadoOC.Anulada;
        orden.MotivoAnulacion = cmd.Motivo;
        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
