using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.RegistrarInventarioInicial;

public record RegistrarInventarioInicialCommand(
    List<InventarioInicialItemDto> Items,
    int BodegaId,
    string? Observacion
) : IRequest<Result>;

public record InventarioInicialItemDto(
    int ProductoId,
    decimal Cantidad,
    decimal CostoUnitario
);