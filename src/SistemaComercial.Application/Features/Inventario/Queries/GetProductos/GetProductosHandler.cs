using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetProductos;

public class GetProductosHandler : IRequestHandler<GetProductosQuery, Result<PagedResult<ProductoDto>>>
{
    private readonly IAppDbContext _db;

    public GetProductosHandler(IAppDbContext db) => _db = db;

    public async Task<Result<PagedResult<ProductoDto>>> Handle(GetProductosQuery request, CancellationToken ct)
    {
        var query = _db.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Marca)
            .Include(p => p.UnidadMedida)
            .Include(p => p.Stocks).ThenInclude(s => s.Bodega)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(s) ||
                p.SKU.ToLower().Contains(s) ||
                (p.CodigoBarras != null && p.CodigoBarras.Contains(s)));
        }

        if (request.CategoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == request.CategoriaId.Value);

        if (request.MarcaId.HasValue)
            query = query.Where(p => p.MarcaId == request.MarcaId.Value);

        if (request.Estado.HasValue)
            query = query.Where(p => p.Estado == request.Estado.Value);

        var total = await query.CountAsync(ct);

        var productos = await query
            .OrderBy(p => p.Nombre)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(ct);

        var dtos = productos.Select(p =>
        {
            var stockTotal = p.Stocks.Sum(s => s.Cantidad);
            var dto = new ProductoDto
            {
                Id = p.Id,
                SKU = p.SKU,
                CodigoBarras = p.CodigoBarras,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria.Nombre,
                MarcaId = p.MarcaId,
                MarcaNombre = p.Marca?.Nombre,
                UnidadMedidaId = p.UnidadMedidaId,
                UnidadMedidaNombre = p.UnidadMedida.Nombre,
                UnidadMedidaAbreviatura = p.UnidadMedida.Abreviatura,
                PrecioCosto = p.PrecioCosto,
                PrecioVenta = p.PrecioVenta,
                PrecioMinimo = p.PrecioMinimo,
                CostoPromedio = p.CostoPromedio,
                StockMinimo = p.StockMinimo,
                StockMaximo = p.StockMaximo,
                ControlaInventario = p.ControlaInventario,
                PermiteVentaNegativa = p.PermiteVentaNegativa,
                ManejaSeries = p.ManejaSeries,
                ManejaLotes = p.ManejaLotes,
                EsKit = p.EsKit,
                Estado = p.Estado,
                FechaVigenciaHasta = p.FechaVigenciaHasta,
                StockTotal = stockTotal,
                CreatedAt = p.CreatedAt,
                Stocks = p.Stocks.Select(s => new StockBodegaDto
                {
                    BodegaId = s.BodegaId,
                    BodegaNombre = s.Bodega.Nombre,
                    Cantidad = s.Cantidad,
                    CantidadReservada = s.CantidadReservada,
                    CantidadDisponible = s.Cantidad - s.CantidadReservada
                }).ToList()
            };
            return dto;
        }).ToList();

        if (request.SoloStockCritico == true)
            dtos = dtos.Where(p => p.StockCritico || p.SinStock).ToList();

        return Result<PagedResult<ProductoDto>>.Ok(new PagedResult<ProductoDto>
        {
            Items = dtos,
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }
}