using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.UpdateEmpresaConfig;

public record UpdateEmpresaConfigCommand(
    string NombreEmpresa,
    string NIT,
    string Direccion,
    string Telefono,
    string Email,
    decimal PorcentajeIVA,
    bool IVAIncluidoEnPrecio,
    string Moneda,
    int DecimalesMoneda,
    bool PermitirInventarioNegativo,
    decimal MontoMaxDescuentoSinAutorizacion,
    decimal PorcentajeMaxDescuentoSinAutorizacion,
    int DiasAlertaVencimientoProducto
) : IRequest<Result>;