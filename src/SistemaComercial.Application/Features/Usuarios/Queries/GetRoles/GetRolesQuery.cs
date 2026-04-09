using MediatR;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Queries.GetRoles;

public record GetRolesQuery : IRequest<Result<List<RolDto>>>;