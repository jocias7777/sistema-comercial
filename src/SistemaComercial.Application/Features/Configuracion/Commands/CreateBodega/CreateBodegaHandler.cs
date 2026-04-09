using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Domain.Entities.Configuracion;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.CreateBodega;

public class CreateBodegaHandler : IRequestHandler<CreateBodegaCommand, Result<BodegaDto>>
{
    private readonly IAppDbContext _db;

    public CreateBodegaHandler(IAppDbContext db) => _db = db;

    public async Task<Result<BodegaDto>> Handle(CreateBodegaCommand cmd, CancellationToken ct)
    {
        var sucursal = await _db.Sucursales.FindAsync(new object[] { cmd.SucursalId }, ct);
        if (sucursal is null)
            return Result<BodegaDto>.Fail("Sucursal no encontrada.");

        var codigoExiste = await _db.Bodegas.AnyAsync(b => b.Codigo == cmd.Codigo, ct);
        if (codigoExiste)
            return Result<BodegaDto>.Fail($"Ya existe una bodega con el código '{cmd.Codigo}'.");

        var bodega = new Bodega
        {
            Nombre = cmd.Nombre,
            Codigo = cmd.Codigo.ToUpper(),
            SucursalId = cmd.SucursalId,
            EsPrincipal = cmd.EsPrincipal,
            Activa = true
        };

        _db.Bodegas.Add(bodega);
        await _db.SaveChangesAsync(ct);

        return Result<BodegaDto>.Ok(new BodegaDto
        {
            Id = bodega.Id,
            Nombre = bodega.Nombre,
            Codigo = bodega.Codigo,
            SucursalId = bodega.SucursalId,
            SucursalNombre = sucursal.Nombre,
            EsPrincipal = bodega.EsPrincipal,
            Activa = bodega.Activa
        });
    }
}