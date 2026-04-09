using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Queries.GetCategorias;

public record GetCategoriasQuery(bool SoloRaices = false) : IRequest<Result<List<CategoriaDto>>>;