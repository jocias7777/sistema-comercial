using MediatR;
using SistemaComercial.Application.Features.Clientes.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.CreateCliente;

public record CreateClienteCommand(
    string NIT,
    bool EsConsumidorFinal,
    string Nombre,
    string? RazonSocial,
    string? Email,
    string? Telefono,
    string? Celular,
    TipoCliente Tipo,
    SegmentoCliente Segmento,
    bool TieneCredito,
    decimal LimiteCredito,
    int DiasCredito,
    int? ListaPrecioId,
    List<CreateDireccionDto>? Direcciones
) : IRequest<Result<ClienteDto>>;

public record CreateDireccionDto(
    string TipoDireccion,
    string Direccion,
    string? Departamento,
    string? Municipio,
    bool EsPrincipal
);
