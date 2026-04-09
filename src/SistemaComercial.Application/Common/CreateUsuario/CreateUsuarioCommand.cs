using MediatR;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.CreateUsuario;

public record CreateUsuarioCommand(
    string Nombre,
    string Apellido,
    string Email,
    string Username,
    string Password,
    int RolId,
    int? SucursalId
) : IRequest<Result<UsuarioDto>>;