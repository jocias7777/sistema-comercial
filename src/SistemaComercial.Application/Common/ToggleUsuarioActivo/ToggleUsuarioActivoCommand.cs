using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.ToggleUsuarioActivo;

public record ToggleUsuarioActivoCommand(int Id) : IRequest<Result>;