using MediatR;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Queries.GetListasPrecios;

public record GetListasPreciosQuery : IRequest<Result<List<ListaPrecioDto>>>;