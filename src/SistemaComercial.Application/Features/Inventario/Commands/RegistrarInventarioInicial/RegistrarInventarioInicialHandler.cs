using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.Services;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.RegistrarInventarioInicial;

public class RegistrarInventarioInicialHandler : IRequestHandler<RegistrarInventarioInicialCommand, Result>
{
    private readonly IAppDbContext _db;
    private readonly CostoPromedioService _cppService;

    public RegistrarInventarioInicialHandler(IAppDbContext db, CostoPromedioService cppService)
    {
        _db = db;
        _cppService = cppService;
    }

    public async Task<Result> Handle(RegistrarInventarioInicialCommand cmd, CancellationToken ct)
    {
        var bodega = await _db.Bodegas.FindAsync(new object[] { cmd.BodegaId }, ct);
        if (bodega is null) return Result.Fail("Bodega no encontrada.");

        foreach (var item in cmd.Items)
        {
            var producto = await _db.Productos.FindAsync(new object[] { item.ProductoId }, ct);
            if (producto is null) continue;

            var stock = await _db.InventarioStocks
                .FirstOrDefaultAsync(s => s.ProductoId == item.ProductoId && s.BodegaId == cmd.BodegaId, ct);

            if (stock is null)
            {
                stock = new InventarioStock
                {
                    ProductoId = item.ProductoId,
                    BodegaId = cmd.BodegaId,
                    Cantidad = 0
                };
                _db.InventarioStocks.Add(stock);
            }

            var nuevoCPP = _cppService.CalcularNuevoCPP(
                stock.Cantidad, producto.CostoPromedio, item.Cantidad, item.CostoUnitario);

            stock.Cantidad += item.Cantidad;
            producto.CostoPromedio = nuevoCPP;

            _db.MovimientosInventario.Add(new MovimientoInventario
            {
                ProductoId = item.ProductoId,
                BodegaId = cmd.BodegaId,
                TipoMovimiento = TipoMovimiento.InventarioInicial,
                DocumentoTipo = "InventarioInicial",
                Cantidad = item.Cantidad,
                CostoUnitario = item.CostoUnitario,
                CostoTotal = item.CostoUnitario * item.Cantidad,
                SaldoResultante = stock.Cantidad,
                CostoPromedioResultante = nuevoCPP,
                Observacion = cmd.Observacion
            });
        }

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}