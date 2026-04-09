using MediatR;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.Login;

public record LoginCommand(string Username, string Password) : IRequest<Result<LoginResponseDto>>;