using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Domain.Entities.Configuracion;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.CreateListaPrecio;

public class CreateListaPrecioHandler : IRequestHandler<CreateListaPrecioCommand, Result<ListaPrecioDto>>
{
    private readonly IAppDbContext _db;

    public CreateListaPrecioHandler(IAppDbContext db) => _db = db;

    public async Task<Result<ListaPrecioDto>> Handle(CreateListaPrecioCommand cmd, CancellationToken ct)
    {
        var codigoExiste = await _db.ListasPrecios.AnyAsync(l => l.Codigo == cmd.Codigo, ct);
        if (codigoExiste)
            return Result<ListaPrecioDto>.Fail($"Ya existe una lista con el código '{cmd.Codigo}'.");

        var lista = new ListaPrecio
        {
            Nombre = cmd.Nombre,
            Codigo = cmd.Codigo.ToUpper(),
            Tipo = cmd.Tipo,
            EsPredeterminada = cmd.EsPredeterminada,
            VigenciaDesde = cmd.VigenciaDesde,
            VigenciaHasta = cmd.VigenciaHasta,
            Activa = true
        };

        _db.ListasPrecios.Add(lista);
        await _db.SaveChangesAsync(ct);

        return Result<ListaPrecioDto>.Ok(new ListaPrecioDto
        {
            Id = lista.Id,
            Nombre = lista.Nombre,
            Codigo = lista.Codigo,
            Tipo = lista.Tipo,
            EsPredeterminada = lista.EsPredeterminada,
            VigenciaDesde = lista.VigenciaDesde,
            VigenciaHasta = lista.VigenciaHasta,
            Activa = lista.Activa
        });
    }
}