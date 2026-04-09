using MediatR;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.CreateBodega;

public record CreateBodegaCommand(
    string Nombre,
    string Codigo,
    int SucursalId,
    bool EsPrincipal
) : IRequest<Result<BodegaDto>>;