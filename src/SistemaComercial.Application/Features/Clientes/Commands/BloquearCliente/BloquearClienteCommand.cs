using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.BloquearCliente;

public record BloquearClienteCommand(int Id, string Motivo) : IRequest<Result>;
