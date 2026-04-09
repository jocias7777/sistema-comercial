using MediatR;
using SistemaComercial.Application.Features.Compras.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.CreateOrdenCompra;

public record CreateOrdenCompraCommand(
    int ProveedorId,
    int SucursalId,
    int BodegaDestinoId,
    DateTime? FechaEsperada,
    string? Observaciones,
    List<OrdenCompraLineaInputDto> Lineas
) : IRequest<Result<OrdenCompraDto>>;

public record OrdenCompraLineaInputDto(
    int ProductoId,
    decimal CantidadOrdenada,
    decimal PrecioUnitario
);
