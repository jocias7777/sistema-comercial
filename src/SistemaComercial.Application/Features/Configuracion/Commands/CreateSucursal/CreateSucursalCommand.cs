using MediatR;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.CreateSucursal;

public record CreateSucursalCommand(
    string Nombre,
    string Codigo,
    string Direccion,
    string Telefono,
    bool EsPrincipal
) : IRequest<Result<SucursalDto>>;