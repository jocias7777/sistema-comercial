using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Queries.GetListasPrecios;

public class GetListasPreciosHandler : IRequestHandler<GetListasPreciosQuery, Result<List<ListaPrecioDto>>>
{
    private readonly IAppDbContext _db;

    public GetListasPreciosHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<ListaPrecioDto>>> Handle(GetListasPreciosQuery request, CancellationToken ct)
    {
        var listas = await _db.ListasPrecios
            .OrderByDescending(l => l.EsPredeterminada)
            .ThenBy(l => l.Nombre)
            .Select(l => new ListaPrecioDto
            {
                Id = l.Id,
                Nombre = l.Nombre,
                Codigo = l.Codigo,
                Tipo = l.Tipo,
                EsPredeterminada = l.EsPredeterminada,
                VigenciaDesde = l.VigenciaDesde,
                VigenciaHasta = l.VigenciaHasta,
                Activa = l.Activa
            })
            .ToListAsync(ct);

        return Result<List<ListaPrecioDto>>.Ok(listas);
    }
}