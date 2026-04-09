using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.TransferirInventario;

public class TransferirInventarioHandler : IRequestHandler<TransferirInventarioCommand, Result>
{
    private readonly IAppDbContext _db;

    public TransferirInventarioHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(TransferirInventarioCommand cmd, CancellationToken ct)
    {
        if (cmd.BodegaOrigenId == cmd.BodegaDestinoId)
            return Result.Fail("La bodega de origen y destino no pueden ser la misma.");

        var producto = await _db.Productos.FindAsync(new object[] { cmd.ProductoId }, ct);
        if (producto is null) return Result.Fail("Producto no encontrado.");

        var stockOrigen = await _db.InventarioStocks
            .FirstOrDefaultAsync(s => s.ProductoId == cmd.ProductoId && s.BodegaId == cmd.BodegaOrigenId, ct);

        if (stockOrigen is null || stockOrigen.Cantidad < cmd.Cantidad)
            return Result.Fail($"Stock insuficiente en bodega de origen. Disponible: {stockOrigen?.Cantidad ?? 0}");

        var stockDestino = await _db.InventarioStocks
            .FirstOrDefaultAsync(s => s.ProductoId == cmd.ProductoId && s.BodegaId == cmd.BodegaDestinoId, ct);

        if (stockDestino is null)
        {
            stockDestino = new InventarioStock
            {
                ProductoId = cmd.ProductoId,
                BodegaId = cmd.BodegaDestinoId,
                Cantidad = 0
            };
            _db.InventarioStocks.Add(stockDestino);
        }

        stockOrigen.Cantidad -= cmd.Cantidad;
        stockDestino.Cantidad += cmd.Cantidad;

        var docNum = $"TRF-{DateTime.UtcNow:yyyyMMddHHmmss}";

        _db.MovimientosInventario.Add(new MovimientoInventario
        {
            ProductoId = cmd.ProductoId,
            BodegaId = cmd.BodegaOrigenId,
            TipoMovimiento = TipoMovimiento.TransferenciaSalida,
            DocumentoTipo = "Transferencia",
            DocumentoNumero = docNum,
            Cantidad = cmd.Cantidad,
            CostoUnitario = producto.CostoPromedio,
            CostoTotal = producto.CostoPromedio * cmd.Cantidad,
            SaldoResultante = stockOrigen.Cantidad,
            CostoPromedioResultante = producto.CostoPromedio,
            Observacion = cmd.Observacion,
            BodegaDestinoId = cmd.BodegaDestinoId
        });

        _db.MovimientosInventario.Add(new MovimientoInventario
        {
            ProductoId = cmd.ProductoId,
            BodegaId = cmd.BodegaDestinoId,
            TipoMovimiento = TipoMovimiento.TransferenciaEntrada,
            DocumentoTipo = "Transferencia",
            DocumentoNumero = docNum,
            Cantidad = cmd.Cantidad,
            CostoUnitario = producto.CostoPromedio,
            CostoTotal = producto.CostoPromedio * cmd.Cantidad,
            SaldoResultante = stockDestino.Cantidad,
            CostoPromedioResultante = producto.CostoPromedio,
            Observacion = cmd.Observacion
        });

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}