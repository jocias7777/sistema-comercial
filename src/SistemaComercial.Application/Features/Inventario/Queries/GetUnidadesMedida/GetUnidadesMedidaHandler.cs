using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetUnidadesMedida;

public class GetUnidadesMedidaHandler : IRequestHandler<GetUnidadesMedidaQuery, Result<List<UnidadMedidaDto>>>
{
    private readonly IAppDbContext _db;

    public GetUnidadesMedidaHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<UnidadMedidaDto>>> Handle(GetUnidadesMedidaQuery request, CancellationToken ct)
    {
        var unidades = await _db.UnidadesMedida
            .Where(u => u.Activa)
            .OrderBy(u => u.Nombre)
            .Select(u => new UnidadMedidaDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Abreviatura = u.Abreviatura,
                Activa = u.Activa
            })
            .ToListAsync(ct);

        return Result<List<UnidadMedidaDto>>.Ok(unidades);
    }
}