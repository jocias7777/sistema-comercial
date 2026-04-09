using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.DesbloquearCliente;

public record DesbloquearClienteCommand(int Id) : IRequest<Result>;
