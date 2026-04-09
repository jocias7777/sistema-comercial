using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetMarcas;

public record GetMarcasQuery : IRequest<Result<List<MarcaDto>>>;