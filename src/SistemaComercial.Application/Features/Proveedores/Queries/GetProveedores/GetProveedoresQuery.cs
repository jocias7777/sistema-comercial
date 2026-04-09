using MediatR;
using SistemaComercial.Application.Features.Proveedores.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Proveedores.Queries.GetProveedores;

public record GetProveedoresQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null
) : IRequest<Result<PagedResult<ProveedorDto>>>;
