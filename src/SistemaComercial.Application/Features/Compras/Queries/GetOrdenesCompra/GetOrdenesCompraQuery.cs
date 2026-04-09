using MediatR;
using SistemaComercial.Application.Features.Compras.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Queries.GetOrdenesCompra;

public record GetOrdenesCompraQuery(
    int Page = 1,
    int PageSize = 20,
    EstadoOC? Estado = null,
    int? ProveedorId = null,
    DateTime? Desde = null,
    DateTime? Hasta = null
) : IRequest<Result<PagedResult<OrdenCompraResumenDto>>>;
