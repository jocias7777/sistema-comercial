using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Queries.GetEmpresaConfig;

public class GetEmpresaConfigHandler : IRequestHandler<GetEmpresaConfigQuery, Result<EmpresaConfigDto>>
{
    private readonly IAppDbContext _db;

    public GetEmpresaConfigHandler(IAppDbContext db) => _db = db;

    public async Task<Result<EmpresaConfigDto>> Handle(GetEmpresaConfigQuery request, CancellationToken ct)
    {
        var config = await _db.EmpresaConfigs.FirstOrDefaultAsync(ct);

        if (config is null)
            return Result<EmpresaConfigDto>.Fail("No se encontró la configuración de empresa.");

        return Result<EmpresaConfigDto>.Ok(new EmpresaConfigDto
        {
            Id = config.Id,
            NombreEmpresa = config.NombreEmpresa,
            NIT = config.NIT,
            Direccion = config.Direccion,
            Telefono = config.Telefono,
            Email = config.Email,
            LogoUrl = config.LogoUrl,
            PorcentajeIVA = config.PorcentajeIVA,
            IVAIncluidoEnPrecio = config.IVAIncluidoEnPrecio,
            Moneda = config.Moneda,
            DecimalesMoneda = config.DecimalesMoneda,
            PermitirInventarioNegativo = config.PermitirInventarioNegativo,
            MontoMaxDescuentoSinAutorizacion = config.MontoMaxDescuentoSinAutorizacion,
            PorcentajeMaxDescuentoSinAutorizacion = config.PorcentajeMaxDescuentoSinAutorizacion,
            DiasAlertaVencimientoProducto = config.DiasAlertaVencimientoProducto
        });
    }
}