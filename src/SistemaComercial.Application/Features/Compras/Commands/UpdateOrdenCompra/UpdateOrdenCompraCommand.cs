using MediatR;
using SistemaComercial.Application.Features.Compras.Commands.CreateOrdenCompra;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.UpdateOrdenCompra;

public record UpdateOrdenCompraCommand(
    int Id,
    int ProveedorId,
    int SucursalId,
    int BodegaDestinoId,
    DateTime? FechaEsperada,
    string? Observaciones,
    List<OrdenCompraLineaInputDto> Lineas
) : IRequest<Result>;
