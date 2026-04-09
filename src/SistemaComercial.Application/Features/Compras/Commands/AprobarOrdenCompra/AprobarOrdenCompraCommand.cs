using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.AprobarOrdenCompra;

public record AprobarOrdenCompraCommand(int OrdenCompraId, int AprobadoPorId) : IRequest<Result>;
