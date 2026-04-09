using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.RegistrarRecepcion;

public record RegistrarRecepcionCommand(
    int OrdenCompraId,
    string? NumeroFacturaProveedor,
    string? Observaciones,
    List<RecepcionLineaInputDto> Lineas
) : IRequest<Result<string>>;

public record RecepcionLineaInputDto(
    int OrdenCompraLineaId,
    int ProductoId,
    decimal CantidadRecibida,
    decimal CostoUnitario,
    decimal CantidadOrdenada
);
