using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Queries.GetBodegas;

public class GetBodegasHandler : IRequestHandler<GetBodegasQuery, Result<List<BodegaDto>>>
{
    private readonly IAppDbContext _db;

    public GetBodegasHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<BodegaDto>>> Handle(GetBodegasQuery request, CancellationToken ct)
    {
        var query = _db.Bodegas.Include(b => b.Sucursal).AsQueryable();

        if (request.SucursalId.HasValue)
            query = query.Where(b => b.SucursalId == request.SucursalId.Value);

        var bodegas = await query
            .OrderBy(b => b.Sucursal.Nombre)
            .ThenBy(b => b.Nombre)
            .Select(b => new BodegaDto
            {
                Id = b.Id,
                Nombre = b.Nombre,
                Codigo = b.Codigo,
                SucursalId = b.SucursalId,
                SucursalNombre = b.Sucursal.Nombre,
                EsPrincipal = b.EsPrincipal,
                Activa = b.Activa
            })
            .ToListAsync(ct);

        return Result<List<BodegaDto>>.Ok(bodegas);
    }
}