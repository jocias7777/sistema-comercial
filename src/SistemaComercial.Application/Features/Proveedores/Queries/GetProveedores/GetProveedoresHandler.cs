using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Proveedores.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Proveedores.Queries.GetProveedores;

public class GetProveedoresHandler : IRequestHandler<GetProveedoresQuery, Result<PagedResult<ProveedorDto>>>
{
    private readonly IAppDbContext _db;

    public GetProveedoresHandler(IAppDbContext db) => _db = db;

    public async Task<Result<PagedResult<ProveedorDto>>> Handle(
        GetProveedoresQuery request, CancellationToken ct)
    {
        var query = _db.Proveedores.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var s = request.Search.ToLower();
            query = query.Where(p =>
                p.Nombre.ToLower().Contains(s) ||
                p.NIT.ToLower().Contains(s) ||
                (p.RazonSocial != null && p.RazonSocial.ToLower().Contains(s)));
        }

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(p => p.Nombre)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new ProveedorDto
            {
                Id = p.Id,
                NIT = p.NIT,
                Nombre = p.Nombre,
                RazonSocial = p.RazonSocial,
                Email = p.Email,
                Telefono = p.Telefono,
                Contacto = p.Contacto,
                DiasCredito = p.DiasCredito,
                CondicionesPago = p.CondicionesPago,
                Activo = p.Activo,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(ct);

        return Result<PagedResult<ProveedorDto>>.Ok(new PagedResult<ProveedorDto>
        {
            Items = items,
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }
}
