using MediatR;
using SistemaComercial.Application.Features.Compras.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Queries.GetOrdenCompraById;

public record GetOrdenCompraByIdQuery(int Id) : IRequest<Result<OrdenCompraDto>>;
