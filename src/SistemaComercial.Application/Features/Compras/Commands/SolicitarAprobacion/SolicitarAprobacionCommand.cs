using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.SolicitarAprobacion;

public record SolicitarAprobacionCommand(int OrdenCompraId) : IRequest<Result>;
