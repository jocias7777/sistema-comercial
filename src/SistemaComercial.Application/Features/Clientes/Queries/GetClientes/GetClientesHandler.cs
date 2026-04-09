using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Clientes.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Queries.GetClientes;

public class GetClientesHandler : IRequestHandler<GetClientesQuery, Result<PagedResult<ClienteResumenDto>>>
{
    private readonly IAppDbContext _db;

    public GetClientesHandler(IAppDbContext db) => _db = db;

    public async Task<Result<PagedResult<ClienteResumenDto>>> Handle(
        GetClientesQuery request, CancellationToken ct)
    {
        var query = _db.Clientes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.ToLower();
            query = query.Where(c =>
                c.Nombre.ToLower().Contains(s) ||
                c.NIT.ToLower().Contains(s) ||
                (c.RazonSocial != null && c.RazonSocial.ToLower().Contains(s)) ||
                (c.Email != null && c.Email.ToLower().Contains(s)));
        }

        if (request.Segmento.HasValue)
            query = query.Where(c => c.Segmento == request.Segmento.Value);

        if (request.Estado.HasValue)
            query = query.Where(c => c.Estado == request.Estado.Value);

        if (request.TieneCredito.HasValue)
            query = query.Where(c => c.TieneCredito == request.TieneCredito.Value);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(c => c.Nombre)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new ClienteResumenDto
            {
                Id = c.Id,
                NIT = c.NIT,
                Nombre = c.Nombre,
                Segmento = c.Segmento,
                Estado = c.Estado,
                TieneCredito = c.TieneCredito,
                LimiteCredito = c.LimiteCredito,
                SaldoPendiente = c.SaldoPendiente,
                UltimaCompra = c.UltimaCompra
            })
            .ToListAsync(ct);

        return Result<PagedResult<ClienteResumenDto>>.Ok(new PagedResult<ClienteResumenDto>
        {
            Items = items,
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }
}
