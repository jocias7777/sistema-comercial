using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.TransferirInventario;

public record TransferirInventarioCommand(
    int ProductoId,
    int BodegaOrigenId,
    int BodegaDestinoId,
    decimal Cantidad,
    string? Observacion
) : IRequest<Result>;