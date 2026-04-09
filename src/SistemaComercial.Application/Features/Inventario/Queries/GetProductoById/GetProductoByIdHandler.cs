using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetProductoById;

public class GetProductoByIdHandler : IRequestHandler<GetProductoByIdQuery, Result<ProductoDto>>
{
    private readonly IAppDbContext _db;

    public GetProductoByIdHandler(IAppDbContext db) => _db = db;

    public async Task<Result<ProductoDto>> Handle(GetProductoByIdQuery request, CancellationToken ct)
    {
        var p = await _db.Productos
            .Include(x => x.Categoria)
            .Include(x => x.Marca)
            .Include(x => x.UnidadMedida)
            .Include(x => x.Stocks).ThenInclude(s => s.Bodega)
            .Include(x => x.Componentes).ThenInclude(c => c.Componente)
            .Include(x => x.Componentes).ThenInclude(c => c.UnidadMedida)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (p is null)
            return Result<ProductoDto>.Fail("Producto no encontrado.");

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
            StockTotal = p.Stocks.Sum(s => s.Cantidad),
            CreatedAt = p.CreatedAt,
            Stocks = p.Stocks.Select(s => new StockBodegaDto
            {
                BodegaId = s.BodegaId,
                BodegaNombre = s.Bodega.Nombre,
                Cantidad = s.Cantidad,
                CantidadReservada = s.CantidadReservada,
                CantidadDisponible = s.Cantidad - s.CantidadReservada
            }).ToList(),
            Componentes = p.Componentes.Select(c => new ComponenteDto
            {
                ProductoComponenteId = c.ProductoComponenteId,
                ComponenteNombre = c.Componente.Nombre,
                ComponenteSKU = c.Componente.SKU,
                Cantidad = c.Cantidad,
                UnidadMedida = c.UnidadMedida.Abreviatura
            }).ToList()
        };

        return Result<ProductoDto>.Ok(dto);
    }
}