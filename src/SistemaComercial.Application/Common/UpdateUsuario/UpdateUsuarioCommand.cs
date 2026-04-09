using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.UpdateUsuario;

public record UpdateUsuarioCommand(
    int Id,
    string Nombre,
    string Apellido,
    string Email,
    int RolId,
    int? SucursalId
) : IRequest<Result>;