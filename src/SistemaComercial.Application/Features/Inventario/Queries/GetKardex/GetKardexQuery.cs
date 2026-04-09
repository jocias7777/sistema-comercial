using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetKardex;

public record GetKardexQuery(
    int ProductoId,
    int? BodegaId = null,
    DateTime? Desde = null,
    DateTime? Hasta = null,
    int Page = 1,
    int PageSize = 50
) : IRequest<Result<PagedResult<MovimientoInventarioDto>>>;