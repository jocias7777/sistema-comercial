using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.UpdateSucursal;

public record UpdateSucursalCommand(
    int Id,
    string Nombre,
    string Codigo,
    string Direccion,
    string Telefono,
    bool EsPrincipal,
    bool Activa
) : IRequest<Result>;