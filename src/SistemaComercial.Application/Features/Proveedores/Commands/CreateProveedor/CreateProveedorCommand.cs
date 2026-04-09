using MediatR;
using SistemaComercial.Application.Features.Proveedores.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Proveedores.Commands.CreateProveedor;

public record CreateProveedorCommand(
    string NIT,
    string Nombre,
    string? RazonSocial,
    string? Email,
    string? Telefono,
    string? Contacto,
    int DiasCredito,
    string? CondicionesPago
) : IRequest<Result<ProveedorDto>>;
