using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.AnularOrdenCompra;

public record AnularOrdenCompraCommand(int OrdenCompraId, string Motivo) : IRequest<Result>;
