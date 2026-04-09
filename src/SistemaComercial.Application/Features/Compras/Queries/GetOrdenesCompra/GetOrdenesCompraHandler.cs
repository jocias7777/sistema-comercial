using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Compras.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Queries.GetOrdenesCompra;

public class GetOrdenesCompraHandler
    : IRequestHandler<GetOrdenesCompraQuery, Result<PagedResult<OrdenCompraResumenDto>>>
{
    private readonly IAppDbContext _db;

    public GetOrdenesCompraHandler(IAppDbContext db) => _db = db;

    public async Task<Result<PagedResult<OrdenCompraResumenDto>>> Handle(
        GetOrdenesCompraQuery request, CancellationToken ct)
    {
        var query = _db.OrdenesCompra
            .Include(oc => oc.Proveedor)
            .Include(oc => oc.Lineas)
            .Include(oc => oc.Recepciones)
            .AsQueryable();

        if (request.Estado.HasValue)
            query = query.Where(oc => oc.Estado == request.Estado.Value);

        if (request.ProveedorId.HasValue)
            query = query.Where(oc => oc.ProveedorId == request.ProveedorId.Value);

        if (request.Desde.HasValue)
            query = query.Where(oc => oc.FechaEmision >= request.Desde.Value);

        if (request.Hasta.HasValue)
            query = query.Where(oc => oc.FechaEmision <= request.Hasta.Value.AddDays(1));

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(oc => oc.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(oc => new OrdenCompraResumenDto
            {
                Id = oc.Id,
                NumeroOC = oc.NumeroOC,
                ProveedorNombre = oc.Proveedor.Nombre,
                FechaEmision = oc.FechaEmision,
                FechaEsperada = oc.FechaEsperada,
                Estado = oc.Estado,
                Total = oc.Total,
                TotalLineas = oc.Lineas.Count,
                TieneRecepciones = oc.Recepciones.Any()
            })
            .ToListAsync(ct);

        return Result<PagedResult<OrdenCompraResumenDto>>.Ok(new PagedResult<OrdenCompraResumenDto>
        {
            Items = items,
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }
}
