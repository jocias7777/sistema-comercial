using MediatR;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.UpdateCliente;

public record UpdateClienteCommand(
    int Id,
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
    int? ListaPrecioId
) : IRequest<Result>;
