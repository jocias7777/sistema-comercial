using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetKardex;

public class GetKardexHandler : IRequestHandler<GetKardexQuery, Result<PagedResult<MovimientoInventarioDto>>>
{
    private readonly IAppDbContext _db;

    public GetKardexHandler(IAppDbContext db) => _db = db;

    public async Task<Result<PagedResult<MovimientoInventarioDto>>> Handle(GetKardexQuery request, CancellationToken ct)
    {
        var query = _db.MovimientosInventario
            .Include(m => m.Producto)
            .Include(m => m.Bodega)
            .Include(m => m.BodegaDestino)
            .Where(m => m.ProductoId == request.ProductoId)
            .AsQueryable();

        if (request.BodegaId.HasValue)
            query = query.Where(m => m.BodegaId == request.BodegaId.Value);

        if (request.Desde.HasValue)
            query = query.Where(m => m.CreatedAt >= request.Desde.Value);

        if (request.Hasta.HasValue)
            query = query.Where(m => m.CreatedAt <= request.Hasta.Value.AddDays(1));

        var total = await query.CountAsync(ct);

        var movimientos = await query
            .OrderByDescending(m => m.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(m => new MovimientoInventarioDto
            {
                Id = m.Id,
                Fecha = m.CreatedAt,
                ProductoId = m.ProductoId,
                ProductoNombre = m.Producto.Nombre,
                ProductoSKU = m.Producto.SKU,
                BodegaId = m.BodegaId,
                BodegaNombre = m.Bodega.Nombre,
                TipoMovimiento = m.TipoMovimiento,
                DocumentoTipo = m.DocumentoTipo,
                DocumentoNumero = m.DocumentoNumero,
                Cantidad = m.Cantidad,
                CostoUnitario = m.CostoUnitario,
                CostoTotal = m.CostoTotal,
                SaldoResultante = m.SaldoResultante,
                CostoPromedioResultante = m.CostoPromedioResultante,
                Observacion = m.Observacion,
                RequirioAutorizacion = m.RequirioAutorizacion,
                BodegaDestinoNombre = m.BodegaDestino != null ? m.BodegaDestino.Nombre : null
            })
            .ToListAsync(ct);

        return Result<PagedResult<MovimientoInventarioDto>>.Ok(new PagedResult<MovimientoInventarioDto>
        {
            Items = movimientos,
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }
}