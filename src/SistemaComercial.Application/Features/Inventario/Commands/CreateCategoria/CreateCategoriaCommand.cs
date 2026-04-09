using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.CreateCategoria;

public record CreateCategoriaCommand(
    string Nombre,
    string? Descripcion,
    int? CategoriaPadreId
) : IRequest<Result<CategoriaDto>>;