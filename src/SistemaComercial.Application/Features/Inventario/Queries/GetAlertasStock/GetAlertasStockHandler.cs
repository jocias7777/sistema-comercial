using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetAlertasStock;

public class GetAlertasStockHandler : IRequestHandler<GetAlertasStockQuery, Result<List<AlertaStockDto>>>
{
    private readonly IAppDbContext _db;

    public GetAlertasStockHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<AlertaStockDto>>> Handle(GetAlertasStockQuery request, CancellationToken ct)
    {
        var productos = await _db.Productos
            .Include(p => p.Categoria)
            .Include(p => p.Stocks)
            .Where(p => p.ControlaInventario && p.Estado == EstadoProducto.Activo)
            .ToListAsync(ct);

        var alertas = new List<AlertaStockDto>();

        foreach (var p in productos)
        {
            var stockTotal = p.Stocks.Sum(s => s.Cantidad);

            if (stockTotal <= 0)
            {
                alertas.Add(new AlertaStockDto
                {
                    ProductoId = p.Id,
                    SKU = p.SKU,
                    Nombre = p.Nombre,
                    CategoriaNombre = p.Categoria.Nombre,
                    StockTotal = stockTotal,
                    StockMinimo = p.StockMinimo,
                    TipoAlerta = TipoAlerta.SinStock
                });
            }
            else if (p.StockMinimo > 0 && stockTotal <= p.StockMinimo)
            {
                alertas.Add(new AlertaStockDto
                {
                    ProductoId = p.Id,
                    SKU = p.SKU,
                    Nombre = p.Nombre,
                    CategoriaNombre = p.Categoria.Nombre,
                    StockTotal = stockTotal,
                    StockMinimo = p.StockMinimo,
                    TipoAlerta = TipoAlerta.StockCritico
                });
            }
            else if (p.StockMaximo > 0 && stockTotal > p.StockMaximo)
            {
                alertas.Add(new AlertaStockDto
                {
                    ProductoId = p.Id,
                    SKU = p.SKU,
                    Nombre = p.Nombre,
                    CategoriaNombre = p.Categoria.Nombre,
                    StockTotal = stockTotal,
                    StockMinimo = p.StockMinimo,
                    TipoAlerta = TipoAlerta.Sobrestock
                });
            }
        }

        return Result<List<AlertaStockDto>>.Ok(alertas.OrderBy(a => (int)a.TipoAlerta).ToList());
    }
}