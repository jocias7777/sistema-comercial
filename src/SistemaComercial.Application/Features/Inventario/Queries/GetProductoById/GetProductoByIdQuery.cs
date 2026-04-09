using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetProductoById;

public record GetProductoByIdQuery(int Id) : IRequest<Result<ProductoDto>>;