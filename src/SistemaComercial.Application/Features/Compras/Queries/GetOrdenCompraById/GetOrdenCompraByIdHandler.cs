using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Compras.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Queries.GetOrdenCompraById;

public class GetOrdenCompraByIdHandler
    : IRequestHandler<GetOrdenCompraByIdQuery, Result<OrdenCompraDto>>
{
    private readonly IAppDbContext _db;

    public GetOrdenCompraByIdHandler(IAppDbContext db) => _db = db;

    public async Task<Result<OrdenCompraDto>> Handle(
        GetOrdenCompraByIdQuery request, CancellationToken ct)
    {
        var oc = await _db.OrdenesCompra
            .Include(x => x.Proveedor)
            .Include(x => x.Sucursal)
            .Include(x => x.BodegaDestino)
            .Include(x => x.AprobadoPor)
            .Include(x => x.Lineas).ThenInclude(l => l.Producto).ThenInclude(p => p.UnidadMedida)
            .Include(x => x.Recepciones).ThenInclude(r => r.Lineas).ThenInclude(rl => rl.Producto)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (oc is null)
            return Result<OrdenCompraDto>.Fail("Orden de compra no encontrada.");

        return Result<OrdenCompraDto>.Ok(new OrdenCompraDto
        {
            Id = oc.Id,
            NumeroOC = oc.NumeroOC,
            ProveedorId = oc.ProveedorId,
            ProveedorNombre = oc.Proveedor.Nombre,
            ProveedorNIT = oc.Proveedor.NIT,
            SucursalId = oc.SucursalId,
            SucursalNombre = oc.Sucursal.Nombre,
            BodegaDestinoId = oc.BodegaDestinoId,
            BodegaDestinoNombre = oc.BodegaDestino.Nombre,
            FechaEmision = oc.FechaEmision,
            FechaEsperada = oc.FechaEsperada,
            Estado = oc.Estado,
            Subtotal = oc.Subtotal,
            TotalIVA = oc.TotalIVA,
            Total = oc.Total,
            Observaciones = oc.Observaciones,
            AprobadoPorNombre = oc.AprobadoPor != null
                ? $"{oc.AprobadoPor.Nombre} {oc.AprobadoPor.Apellido}" : null,
            FechaAprobacion = oc.FechaAprobacion,
            MotivoAnulacion = oc.MotivoAnulacion,
            CreatedAt = oc.CreatedAt,
            Lineas = oc.Lineas.Select(l => new OrdenCompraLineaDto
            {
                Id = l.Id,
                ProductoId = l.ProductoId,
                ProductoNombre = l.Producto.Nombre,
                ProductoSKU = l.Producto.SKU,
                UnidadMedida = l.Producto.UnidadMedida.Abreviatura,
                CantidadOrdenada = l.CantidadOrdenada,
                CantidadRecibida = l.CantidadRecibida,
                CantidadPendiente = l.CantidadPendiente,
                PrecioUnitario = l.PrecioUnitario,
                Subtotal = l.Subtotal,
                Completa = l.Completa
            }).ToList(),
            Recepciones = oc.Recepciones.Select(r => new RecepcionCompraDto
            {
                Id = r.Id,
                NumeroRecepcion = r.NumeroRecepcion,
                FechaRecepcion = r.FechaRecepcion,
                NumeroFacturaProveedor = r.NumeroFacturaProveedor,
                EsRecepcionParcial = r.EsRecepcionParcial,
                TotalRecepcion = r.TotalRecepcion,
                Observaciones = r.Observaciones,
                Lineas = r.Lineas.Select(rl => new RecepcionCompraLineaDto
                {
                    Id = rl.Id,
                    ProductoId = rl.ProductoId,
                    ProductoNombre = rl.Producto.Nombre,
                    CantidadOrdenada = rl.CantidadOrdenada,
                    CantidadRecibida = rl.CantidadRecibida,
                    CostoUnitario = rl.CostoUnitario,
                    CostoTotal = rl.CostoTotal,
                    DiferenciaCantidad = rl.DiferenciaCantidad
                }).ToList()
            }).ToList()
        });
    }
}
