using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetAlertasStock;

public record GetAlertasStockQuery : IRequest<Result<List<AlertaStockDto>>>;