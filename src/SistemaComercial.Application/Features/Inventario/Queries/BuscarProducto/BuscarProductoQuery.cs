using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.BuscarProducto;

public record BuscarProductoQuery(string Q, int? BodegaId = null) : IRequest<Result<List<ProductoDto>>>;