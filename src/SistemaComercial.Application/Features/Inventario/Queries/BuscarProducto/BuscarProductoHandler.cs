using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.BuscarProducto;

public class BuscarProductoHandler : IRequestHandler<BuscarProductoQuery, Result<List<ProductoDto>>>
{
    private readonly IAppDbContext _db;

    public BuscarProductoHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<ProductoDto>>> Handle(BuscarProductoQuery request, CancellationToken ct)
    {
        var q = request.Q.ToLower();

        var productos = await _db.Productos
            .Include(p => p.Categoria)
            .Include(p => p.UnidadMedida)
            .Include(p => p.Stocks)
            .Where(p =>
                p.Estado == EstadoProducto.Activo &&
                (p.Nombre.ToLower().Contains(q) ||
                 p.SKU.ToLower().Contains(q) ||
                 (p.CodigoBarras != null && p.CodigoBarras.Contains(q))))
            .Take(10)
            .ToListAsync(ct);

        var dtos = productos.Select(p => new ProductoDto
        {
            Id = p.Id,
            SKU = p.SKU,
            CodigoBarras = p.CodigoBarras,
            Nombre = p.Nombre,
            CategoriaId = p.CategoriaId,
            CategoriaNombre = p.Categoria.Nombre,
            UnidadMedidaId = p.UnidadMedidaId,
            UnidadMedidaNombre = p.UnidadMedida.Nombre,
            UnidadMedidaAbreviatura = p.UnidadMedida.Abreviatura,
            PrecioVenta = p.PrecioVenta,
            PrecioMinimo = p.PrecioMinimo,
            CostoPromedio = p.CostoPromedio,
            StockMinimo = p.StockMinimo,
            ControlaInventario = p.ControlaInventario,
            PermiteVentaNegativa = p.PermiteVentaNegativa,
            EsKit = p.EsKit,
            Estado = p.Estado,
            StockTotal = request.BodegaId.HasValue
                ? p.Stocks.Where(s => s.BodegaId == request.BodegaId.Value).Sum(s => s.Cantidad)
                : p.Stocks.Sum(s => s.Cantidad)
        }).ToList();

        return Result<List<ProductoDto>>.Ok(dtos);
    }
}