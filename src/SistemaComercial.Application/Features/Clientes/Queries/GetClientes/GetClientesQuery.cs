using MediatR;
using SistemaComercial.Application.Features.Clientes.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Queries.GetClientes;

public record GetClientesQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    SegmentoCliente? Segmento = null,
    EstadoCliente? Estado = null,
    bool? TieneCredito = null
) : IRequest<Result<PagedResult<ClienteResumenDto>>>;
