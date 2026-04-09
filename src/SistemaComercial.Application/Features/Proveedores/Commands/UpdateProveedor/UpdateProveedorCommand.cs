using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Proveedores.Commands.UpdateProveedor;

public record UpdateProveedorCommand(
    int Id,
    string Nombre,
    string? RazonSocial,
    string? Email,
    string? Telefono,
    string? Contacto,
    int DiasCredito,
    string? CondicionesPago,
    bool Activo
) : IRequest<Result>;
