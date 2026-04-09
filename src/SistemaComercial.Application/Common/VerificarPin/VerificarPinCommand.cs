using MediatR;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Commands.VerificarPin;

public record VerificarPinCommand(string Pin, string Accion) : IRequest<Result<VerificarPinResponseDto>>;