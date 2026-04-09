using MediatR;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Queries.GetBodegas;

public record GetBodegasQuery(int? SucursalId = null) : IRequest<Result<List<BodegaDto>>>;