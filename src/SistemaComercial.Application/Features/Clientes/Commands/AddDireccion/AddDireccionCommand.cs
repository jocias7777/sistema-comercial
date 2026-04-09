using MediatR;
using SistemaComercial.Application.Features.Clientes.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.AddDireccion;

public record AddDireccionCommand(
    int ClienteId,
    string TipoDireccion,
    string Direccion,
    string? Departamento,
    string? Municipio,
    bool EsPrincipal
) : IRequest<Result<ClienteDireccionDto>>;
