using MediatR;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Queries.GetSucursales;

public record GetSucursalesQuery(bool? SoloActivas = null) : IRequest<Result<List<SucursalDto>>>;