using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.AjustarInventario;

public record AjustarInventarioCommand(
    int ProductoId,
    int BodegaId,
    bool EsPositivo,
    decimal Cantidad,
    decimal? CostoUnitario,
    string Justificacion,
    bool AutorizadoPorSupervisor = false,
    int? AutorizadoPorId = null
) : IRequest<Result>;