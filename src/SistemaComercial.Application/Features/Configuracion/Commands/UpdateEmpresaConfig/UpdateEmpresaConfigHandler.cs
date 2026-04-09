using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.UpdateEmpresaConfig;

public class UpdateEmpresaConfigHandler : IRequestHandler<UpdateEmpresaConfigCommand, Result>
{
    private readonly IAppDbContext _db;

    public UpdateEmpresaConfigHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(UpdateEmpresaConfigCommand cmd, CancellationToken ct)
    {
        var config = await _db.EmpresaConfigs.FirstOrDefaultAsync(ct);

        if (config is null)
            return Result.Fail("No se encontró la configuración.");

        config.NombreEmpresa = cmd.NombreEmpresa;
        config.NIT = cmd.NIT;
        config.Direccion = cmd.Direccion;
        config.Telefono = cmd.Telefono;
        config.Email = cmd.Email;
        config.PorcentajeIVA = cmd.PorcentajeIVA;
        config.IVAIncluidoEnPrecio = cmd.IVAIncluidoEnPrecio;
        config.Moneda = cmd.Moneda;
        config.DecimalesMoneda = cmd.DecimalesMoneda;
        config.PermitirInventarioNegativo = cmd.PermitirInventarioNegativo;
        config.MontoMaxDescuentoSinAutorizacion = cmd.MontoMaxDescuentoSinAutorizacion;
        config.PorcentajeMaxDescuentoSinAutorizacion = cmd.PorcentajeMaxDescuentoSinAutorizacion;
        config.DiasAlertaVencimientoProducto = cmd.DiasAlertaVencimientoProducto;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}