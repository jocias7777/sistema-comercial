using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.UpdateProducto;

public class UpdateProductoHandler : IRequestHandler<UpdateProductoCommand, Result>
{
    private readonly IAppDbContext _db;

    public UpdateProductoHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(UpdateProductoCommand cmd, CancellationToken ct)
    {
        var producto = await _db.Productos.FindAsync(new object[] { cmd.Id }, ct);
        if (producto is null)
            return Result.Fail("Producto no encontrado.");

        if (!string.IsNullOrWhiteSpace(cmd.CodigoBarras) &&
            await _db.Productos.AnyAsync(p => p.CodigoBarras == cmd.CodigoBarras && p.Id != cmd.Id, ct))
            return Result.Fail("Ya existe otro producto con ese código de barras.");

        producto.CodigoBarras = cmd.CodigoBarras;
        producto.Nombre = cmd.Nombre;
        producto.Descripcion = cmd.Descripcion;
        producto.CategoriaId = cmd.CategoriaId;
        producto.MarcaId = cmd.MarcaId;
        producto.UnidadMedidaId = cmd.UnidadMedidaId;
        producto.PrecioCosto = cmd.PrecioCosto;
        producto.PrecioVenta = cmd.PrecioVenta;
        producto.PrecioMinimo = cmd.PrecioMinimo;
        producto.StockMinimo = cmd.StockMinimo;
        producto.StockMaximo = cmd.StockMaximo;
        producto.ControlaInventario = cmd.ControlaInventario;
        producto.PermiteVentaNegativa = cmd.PermiteVentaNegativa;
        producto.ManejaSeries = cmd.ManejaSeries;
        producto.ManejaLotes = cmd.ManejaLotes;
        producto.Estado = cmd.Estado;
        producto.FechaVigenciaHasta = cmd.FechaVigenciaHasta;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}