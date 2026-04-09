using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.CreateProducto;

public class CreateProductoHandler : IRequestHandler<CreateProductoCommand, Result<ProductoDto>>
{
    private readonly IAppDbContext _db;

    public CreateProductoHandler(IAppDbContext db) => _db = db;

    public async Task<Result<ProductoDto>> Handle(CreateProductoCommand cmd, CancellationToken ct)
    {
        // Generar SKU si no se proporcionó
        var sku = cmd.SKU;
        if (string.IsNullOrWhiteSpace(sku))
            sku = await GenerarSKUAsync(ct);

        if (await _db.Productos.AnyAsync(p => p.SKU == sku, ct))
            return Result<ProductoDto>.Fail($"Ya existe un producto con el SKU '{sku}'.");

        if (!string.IsNullOrWhiteSpace(cmd.CodigoBarras) &&
            await _db.Productos.AnyAsync(p => p.CodigoBarras == cmd.CodigoBarras, ct))
            return Result<ProductoDto>.Fail("Ya existe un producto con ese código de barras.");

        var categoria = await _db.Categorias.FindAsync(new object[] { cmd.CategoriaId }, ct);
        if (categoria is null)
            return Result<ProductoDto>.Fail("Categoría no encontrada.");

        var unidad = await _db.UnidadesMedida.FindAsync(new object[] { cmd.UnidadMedidaId }, ct);
        if (unidad is null)
            return Result<ProductoDto>.Fail("Unidad de medida no encontrada.");

        var producto = new Producto
        {
            SKU = sku.ToUpper(),
            CodigoBarras = cmd.CodigoBarras,
            Nombre = cmd.Nombre,
            Descripcion = cmd.Descripcion,
            CategoriaId = cmd.CategoriaId,
            MarcaId = cmd.MarcaId,
            UnidadMedidaId = cmd.UnidadMedidaId,
            PrecioCosto = cmd.PrecioCosto,
            PrecioVenta = cmd.PrecioVenta,
            PrecioMinimo = cmd.PrecioMinimo,
            CostoPromedio = cmd.PrecioCosto,
            StockMinimo = cmd.StockMinimo,
            StockMaximo = cmd.StockMaximo,
            ControlaInventario = cmd.ControlaInventario,
            PermiteVentaNegativa = cmd.PermiteVentaNegativa,
            ManejaSeries = cmd.ManejaSeries,
            ManejaLotes = cmd.ManejaLotes,
            EsKit = cmd.EsKit,
            Estado = cmd.Estado,
            FechaVigenciaHasta = cmd.FechaVigenciaHasta
        };

        _db.Productos.Add(producto);
        await _db.SaveChangesAsync(ct);

        // Agregar componentes si es kit
        if (cmd.EsKit && cmd.Componentes?.Any() == true)
        {
            foreach (var comp in cmd.Componentes)
            {
                _db.ProductoComponentes.Add(new ProductoComponente
                {
                    ProductoKitId = producto.Id,
                    ProductoComponenteId = comp.ProductoComponenteId,
                    Cantidad = comp.Cantidad,
                    UnidadMedidaId = comp.UnidadMedidaId
                });
            }
            await _db.SaveChangesAsync(ct);
        }

        return Result<ProductoDto>.Ok(new ProductoDto
        {
            Id = producto.Id,
            SKU = producto.SKU,
            Nombre = producto.Nombre,
            CategoriaId = producto.CategoriaId,
            CategoriaNombre = categoria.Nombre,
            UnidadMedidaId = producto.UnidadMedidaId,
            UnidadMedidaNombre = unidad.Nombre,
            UnidadMedidaAbreviatura = unidad.Abreviatura,
            PrecioCosto = producto.PrecioCosto,
            PrecioVenta = producto.PrecioVenta,
            PrecioMinimo = producto.PrecioMinimo,
            CostoPromedio = producto.CostoPromedio,
            Estado = producto.Estado,
            ControlaInventario = producto.ControlaInventario,
            EsKit = producto.EsKit,
            StockTotal = 0,
            CreatedAt = producto.CreatedAt
        });
    }

    private async Task<string> GenerarSKUAsync(CancellationToken ct)
    {
        var ultimo = await _db.Productos
            .OrderByDescending(p => p.Id)
            .Select(p => p.Id)
            .FirstOrDefaultAsync(ct);

        return $"SKU-{(ultimo + 1):D6}";
    }
}