using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Domain.Entities.Configuracion;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.CreateSucursal;

public class CreateSucursalHandler : IRequestHandler<CreateSucursalCommand, Result<SucursalDto>>
{
    private readonly IAppDbContext _db;

    public CreateSucursalHandler(IAppDbContext db) => _db = db;

    public async Task<Result<SucursalDto>> Handle(CreateSucursalCommand cmd, CancellationToken ct)
    {
        var codigoExiste = await _db.Sucursales
            .AnyAsync(s => s.Codigo == cmd.Codigo, ct);

        if (codigoExiste)
            return Result<SucursalDto>.Fail($"Ya existe una sucursal con el código '{cmd.Codigo}'.");

        var sucursal = new Sucursal
        {
            Nombre = cmd.Nombre,
            Codigo = cmd.Codigo.ToUpper(),
            Direccion = cmd.Direccion,
            Telefono = cmd.Telefono,
            EsPrincipal = cmd.EsPrincipal,
            Activa = true
        };

        _db.Sucursales.Add(sucursal);
        await _db.SaveChangesAsync(ct);

        return Result<SucursalDto>.Ok(new SucursalDto
        {
            Id = sucursal.Id,
            Nombre = sucursal.Nombre,
            Codigo = sucursal.Codigo,
            Direccion = sucursal.Direccion,
            Telefono = sucursal.Telefono,
            EsPrincipal = sucursal.EsPrincipal,
            Activa = sucursal.Activa
        });
    }
}