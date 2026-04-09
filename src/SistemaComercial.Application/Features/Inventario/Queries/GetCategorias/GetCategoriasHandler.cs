using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetCategorias;

public class GetCategoriasHandler : IRequestHandler<GetCategoriasQuery, Result<List<CategoriaDto>>>
{
    private readonly IAppDbContext _db;

    public GetCategoriasHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<CategoriaDto>>> Handle(GetCategoriasQuery request, CancellationToken ct)
    {
        var query = _db.Categorias
            .Include(c => c.CategoriaPadre)
            .Include(c => c.Subcategorias)
            .AsQueryable();

        if (request.SoloRaices)
            query = query.Where(c => c.CategoriaPadreId == null);

        var categorias = await query
            .OrderBy(c => c.Nombre)
            .ToListAsync(ct);

        var dtos = categorias.Select(c => new CategoriaDto
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Descripcion = c.Descripcion,
            CategoriaPadreId = c.CategoriaPadreId,
            CategoriaPadreNombre = c.CategoriaPadre?.Nombre,
            Activa = c.Activa,
            Subcategorias = c.Subcategorias.Select(s => new CategoriaDto
            {
                Id = s.Id,
                Nombre = s.Nombre,
                Activa = s.Activa,
                CategoriaPadreId = s.CategoriaPadreId
            }).ToList()
        }).ToList();

        return Result<List<CategoriaDto>>.Ok(dtos);
    }
}