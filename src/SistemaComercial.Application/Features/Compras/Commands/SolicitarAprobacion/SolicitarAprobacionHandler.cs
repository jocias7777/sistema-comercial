using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.SolicitarAprobacion;

public class SolicitarAprobacionHandler : IRequestHandler<SolicitarAprobacionCommand, Result>
{
    private readonly IAppDbContext _db;

    public SolicitarAprobacionHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(SolicitarAprobacionCommand cmd, CancellationToken ct)
    {
        var orden = await _db.OrdenesCompra.FindAsync(new object[] { cmd.OrdenCompraId }, ct);
        if (orden is null) return Result.Fail("Orden no encontrada.");
        if (orden.Estado != EstadoOC.Borrador)
            return Result.Fail("Solo se pueden enviar a aprobación órdenes en Borrador.");

        orden.Estado = EstadoOC.Pendiente;
        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
