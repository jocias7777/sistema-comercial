using MediatR;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Commands.CreateListaPrecio;

public record CreateListaPrecioCommand(
    string Nombre,
    string Codigo,
    TipoListaPrecio Tipo,
    bool EsPredeterminada,
    DateTime? VigenciaDesde,
    DateTime? VigenciaHasta
) : IRequest<Result<ListaPrecioDto>>;