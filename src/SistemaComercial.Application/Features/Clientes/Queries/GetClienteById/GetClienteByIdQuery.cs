using MediatR;
using SistemaComercial.Application.Features.Clientes.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Queries.GetClienteById;

public record GetClienteByIdQuery(int Id) : IRequest<Result<ClienteDto>>;
