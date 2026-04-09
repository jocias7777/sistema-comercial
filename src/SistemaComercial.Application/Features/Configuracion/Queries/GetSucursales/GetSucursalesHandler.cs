using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Queries.GetSucursales;

public class GetSucursalesHandler : IRequestHandler<GetSucursalesQuery, Result<List<SucursalDto>>>
{
    private readonly IAppDbContext _db;

    public GetSucursalesHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<SucursalDto>>> Handle(GetSucursalesQuery request, CancellationToken ct)
    {
        var query = _db.Sucursales.AsQueryable();

        if (request.SoloActivas.HasValue)
            query = query.Where(s => s.Activa == request.SoloActivas.Value);

        var sucursales = await query
            .OrderBy(s => s.EsPrincipal ? 0 : 1)
            .ThenBy(s => s.Nombre)
            .Select(s => new SucursalDto
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Codigo = s.Codigo,
                Direccion = s.Direccion,
                Telefono = s.Telefono,
                EsPrincipal = s.EsPrincipal,
                Activa = s.Activa
            })
            .ToListAsync(ct);

        return Result<List<SucursalDto>>.Ok(sucursales);
    }
}