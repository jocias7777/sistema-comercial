using MediatR;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Queries.GetUsuarios;

public record GetUsuariosQuery(
    int Page = 1,
    int PageSize = 20,
    string? Busqueda = null,
    int? RolId = null,
    int? SucursalId = null,
    bool? Activo = null
) : IRequest<Result<PagedResult<UsuarioDto>>>;