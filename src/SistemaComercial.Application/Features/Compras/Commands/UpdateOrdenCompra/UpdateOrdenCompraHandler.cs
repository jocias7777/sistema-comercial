using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Domain.Entities.Compras;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.UpdateOrdenCompra;

public class UpdateOrdenCompraHandler : IRequestHandler<UpdateOrdenCompraCommand, Result>
{
    private readonly IAppDbContext _db;

    public UpdateOrdenCompraHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(UpdateOrdenCompraCommand cmd, CancellationToken ct)
    {
        var orden = await _db.OrdenesCompra
            .Include(oc => oc.Lineas)
            .FirstOrDefaultAsync(oc => oc.Id == cmd.Id, ct);

        if (orden is null) return Result.Fail("Orden no encontrada.");
        if (orden.Estado != EstadoOC.Borrador)
            return Result.Fail("Solo se pueden editar órdenes en estado Borrador.");

        var config = await _db.EmpresaConfigs.FirstOrDefaultAsync(ct);
        var pctIVA = config?.PorcentajeIVA ?? 12m;

        decimal subtotal = cmd.Lineas.Sum(l => l.CantidadOrdenada * l.PrecioUnitario);
        decimal totalIVA = Math.Round(subtotal * (pctIVA / 100), 2);

        orden.ProveedorId = cmd.ProveedorId;
        orden.SucursalId = cmd.SucursalId;
        orden.BodegaDestinoId = cmd.BodegaDestinoId;
        orden.FechaEsperada = cmd.FechaEsperada;
        orden.Observaciones = cmd.Observaciones;
        orden.Subtotal = subtotal;
        orden.TotalIVA = totalIVA;
        orden.Total = subtotal + totalIVA;

        foreach (var linea in orden.Lineas.ToList())
            _db.OrdenCompraLineas.Remove(linea);

        foreach (var linea in cmd.Lineas)
        {
            _db.OrdenCompraLineas.Add(new OrdenCompraLinea
            {
                OrdenCompraId = orden.Id,
                ProductoId = linea.ProductoId,
                CantidadOrdenada = linea.CantidadOrdenada,
                PrecioUnitario = linea.PrecioUnitario,
                Subtotal = linea.CantidadOrdenada * linea.PrecioUnitario
            });
        }

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
