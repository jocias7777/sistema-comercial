using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetUnidadesMedida;

public record GetUnidadesMedidaQuery : IRequest<Result<List<UnidadMedidaDto>>>;