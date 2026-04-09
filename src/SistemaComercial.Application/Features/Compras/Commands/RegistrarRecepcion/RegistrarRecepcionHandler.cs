using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.Services;
using SistemaComercial.Domain.Entities.Compras;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.RegistrarRecepcion;

public class RegistrarRecepcionHandler : IRequestHandler<RegistrarRecepcionCommand, Result<string>>
{
    private readonly IAppDbContext _db;
    private readonly CostoPromedioService _cpp;

    public RegistrarRecepcionHandler(IAppDbContext db, CostoPromedioService cpp)
    {
        _db = db;
        _cpp = cpp;
    }

    public async Task<Result<string>> Handle(RegistrarRecepcionCommand cmd, CancellationToken ct)
    {
        var orden = await _db.OrdenesCompra
            .Include(oc => oc.Lineas)
            .FirstOrDefaultAsync(oc => oc.Id == cmd.OrdenCompraId, ct);

        if (orden is null) return Result<string>.Fail("Orden no encontrada.");

        if (orden.Estado != EstadoOC.Aprobada && orden.Estado != EstadoOC.RecepcionParcial)
            return Result<string>.Fail("La orden debe estar Aprobada para recibir mercancía.");

        if (!cmd.Lineas.Any())
            return Result<string>.Fail("Debe especificar al menos una línea a recibir.");

        var ultimaRec = await _db.RecepcionesCompra
            .OrderByDescending(r => r.Id)
            .Select(r => r.Id)
            .FirstOrDefaultAsync(ct);
        var numeroRec = $"REC-{DateTime.UtcNow:yyyy}-{(ultimaRec + 1):D5}";

        decimal totalRecepcion = cmd.Lineas.Sum(l => l.CantidadRecibida * l.CostoUnitario);

        var recepcion = new RecepcionCompra
        {
            NumeroRecepcion = numeroRec,
            OrdenCompraId = cmd.OrdenCompraId,
            FechaRecepcion = DateTime.UtcNow,
            NumeroFacturaProveedor = cmd.NumeroFacturaProveedor,
            Observaciones = cmd.Observaciones,
            TotalRecepcion = totalRecepcion
        };

        _db.RecepcionesCompra.Add(recepcion);
        await _db.SaveChangesAsync(ct);

        foreach (var linea in cmd.Lineas)
        {
            var ocLinea = orden.Lineas.FirstOrDefault(l => l.Id == linea.OrdenCompraLineaId);
            decimal difCosto = ocLinea != null
                ? (linea.CostoUnitario - ocLinea.PrecioUnitario) * linea.CantidadRecibida
                : 0;

            _db.RecepcionCompraLineas.Add(new RecepcionCompraLinea
            {
                RecepcionCompraId = recepcion.Id,
                OrdenCompraLineaId = linea.OrdenCompraLineaId,
                ProductoId = linea.ProductoId,
                CantidadRecibida = linea.CantidadRecibida,
                CantidadOrdenada = linea.CantidadOrdenada,
                CostoUnitario = linea.CostoUnitario,
                CostoTotal = linea.CantidadRecibida * linea.CostoUnitario,
                DiferenciaCosto = difCosto
            });

            if (ocLinea != null)
                ocLinea.CantidadRecibida += linea.CantidadRecibida;

            var producto = await _db.Productos.FindAsync(new object[] { linea.ProductoId }, ct);
            if (producto is null) continue;

            var stock = await _db.InventarioStocks
                .FirstOrDefaultAsync(s =>
                    s.ProductoId == linea.ProductoId &&
                    s.BodegaId == orden.BodegaDestinoId, ct);

            if (stock is null)
            {
                stock = new InventarioStock
                {
                    ProductoId = linea.ProductoId,
                    BodegaId = orden.BodegaDestinoId,
                    Cantidad = 0
                };
                _db.InventarioStocks.Add(stock);
                await _db.SaveChangesAsync(ct);
            }

            var nuevoCPP = _cpp.CalcularNuevoCPP(
                stock.Cantidad,
                producto.CostoPromedio,
                linea.CantidadRecibida,
                linea.CostoUnitario);

            stock.Cantidad += linea.CantidadRecibida;
            producto.CostoPromedio = nuevoCPP;
            producto.PrecioCosto = linea.CostoUnitario;

            _db.MovimientosInventario.Add(new MovimientoInventario
            {
                ProductoId = linea.ProductoId,
                BodegaId = orden.BodegaDestinoId,
                TipoMovimiento = TipoMovimiento.EntradaCompra,
                DocumentoTipo = "OrdenCompra",
                DocumentoId = orden.Id,
                DocumentoNumero = orden.NumeroOC,
                Cantidad = linea.CantidadRecibida,
                CostoUnitario = linea.CostoUnitario,
                CostoTotal = linea.CantidadRecibida * linea.CostoUnitario,
                SaldoResultante = stock.Cantidad,
                CostoPromedioResultante = nuevoCPP,
                Observacion = $"Recepción {numeroRec}"
            });
        }

        bool todasCompletas = orden.Lineas.All(l => l.Completa);
        orden.Estado = todasCompletas ? EstadoOC.Completada : EstadoOC.RecepcionParcial;
        recepcion.EsRecepcionParcial = !todasCompletas;

        foreach (var linea in cmd.Lineas)
        {
            var pp = await _db.ProveedorProductos
                .FirstOrDefaultAsync(pp =>
                    pp.ProveedorId == orden.ProveedorId &&
                    pp.ProductoId == linea.ProductoId, ct);

            if (pp is null)
            {
                _db.ProveedorProductos.Add(new Domain.Entities.Proveedores.ProveedorProducto
                {
                    ProveedorId = orden.ProveedorId,
                    ProductoId = linea.ProductoId,
                    PrecioUltimo = linea.CostoUnitario,
                    PrecioPromedio = linea.CostoUnitario,
                    FechaUltimaCompra = DateTime.UtcNow
                });
            }
            else
            {
                pp.PrecioUltimo = linea.CostoUnitario;
                pp.PrecioPromedio = (pp.PrecioPromedio + linea.CostoUnitario) / 2;
                pp.FechaUltimaCompra = DateTime.UtcNow;
            }
        }

        await _db.SaveChangesAsync(ct);
        return Result<string>.Ok(numeroRec);
    }
}
