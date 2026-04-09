using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetProductos;

public record GetProductosQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    int? CategoriaId = null,
    int? MarcaId = null,
    EstadoProducto? Estado = null,
    bool? SoloStockCritico = null
) : IRequest<Result<PagedResult<ProductoDto>>>;