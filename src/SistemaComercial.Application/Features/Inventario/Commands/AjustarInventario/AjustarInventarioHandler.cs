using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.Services;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.AjustarInventario;

public class AjustarInventarioHandler : IRequestHandler<AjustarInventarioCommand, Result>
{
    private readonly IAppDbContext _db;
    private readonly CostoPromedioService _cppService;

    public AjustarInventarioHandler(IAppDbContext db, CostoPromedioService cppService)
    {
        _db = db;
        _cppService = cppService;
    }

    public async Task<Result> Handle(AjustarInventarioCommand cmd, CancellationToken ct)
    {
        var producto = await _db.Productos.FindAsync(new object[] { cmd.ProductoId }, ct);
        if (producto is null) return Result.Fail("Producto no encontrado.");

        var bodega = await _db.Bodegas.FindAsync(new object[] { cmd.BodegaId }, ct);
        if (bodega is null) return Result.Fail("Bodega no encontrada.");

        var stock = await _db.InventarioStocks
            .FirstOrDefaultAsync(s => s.ProductoId == cmd.ProductoId && s.BodegaId == cmd.BodegaId, ct);

        if (stock is null)
        {
            stock = new InventarioStock
            {
                ProductoId = cmd.ProductoId,
                BodegaId = cmd.BodegaId,
                Cantidad = 0
            };
            _db.InventarioStocks.Add(stock);
        }

        var tipoMovimiento = cmd.EsPositivo ? TipoMovimiento.AjustePositivo : TipoMovimiento.AjusteNegativo;
        decimal costoUnitario = cmd.CostoUnitario ?? producto.CostoPromedio;
        decimal nuevoCPP = producto.CostoPromedio;
        decimal cantidadAnterior = stock.Cantidad;

        if (cmd.EsPositivo)
        {
            nuevoCPP = _cppService.CalcularNuevoCPP(
                stock.Cantidad, producto.CostoPromedio, cmd.Cantidad, costoUnitario);
            stock.Cantidad += cmd.Cantidad;
            producto.CostoPromedio = nuevoCPP;
        }
        else
        {
            var resultante = stock.Cantidad - cmd.Cantidad;

            if (resultante < 0)
            {
                var config = await _db.EmpresaConfigs.FirstOrDefaultAsync(ct);
                bool permiteNeg = config?.PermitirInventarioNegativo == true || producto.PermiteVentaNegativa;

                if (!permiteNeg && !cmd.AutorizadoPorSupervisor)
                    return Result.Fail("REQUIERE_AUTORIZACION");

                if (!permiteNeg && !cmd.AutorizadoPorSupervisor)
                    return Result.Fail("Stock insuficiente. Se requiere autorización de supervisor.");
            }

            stock.Cantidad -= cmd.Cantidad;
        }

        var movimiento = new MovimientoInventario
        {
            ProductoId = cmd.ProductoId,
            BodegaId = cmd.BodegaId,
            TipoMovimiento = tipoMovimiento,
            DocumentoTipo = "Ajuste",
            Cantidad = cmd.Cantidad,
            CostoUnitario = costoUnitario,
            CostoTotal = costoUnitario * cmd.Cantidad,
            SaldoResultante = stock.Cantidad,
            CostoPromedioResultante = nuevoCPP,
            Observacion = cmd.Justificacion,
            RequirioAutorizacion = cmd.AutorizadoPorSupervisor,
            AutorizadoPorId = cmd.AutorizadoPorId,
            JustificacionInventarioNegativo = !cmd.EsPositivo && stock.Cantidad < 0 ? cmd.Justificacion : null
        };

        _db.MovimientosInventario.Add(movimiento);
        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}