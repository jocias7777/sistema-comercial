using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetMarcas;

public class GetMarcasHandler : IRequestHandler<GetMarcasQuery, Result<List<MarcaDto>>>
{
    private readonly IAppDbContext _db;

    public GetMarcasHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<MarcaDto>>> Handle(GetMarcasQuery request, CancellationToken ct)
    {
        var marcas = await _db.Marcas
            .OrderBy(m => m.Nombre)
            .Select(m => new MarcaDto { Id = m.Id, Nombre = m.Nombre, Activa = m.Activa })
            .ToListAsync(ct);

        return Result<List<MarcaDto>>.Ok(marcas);
    }
}