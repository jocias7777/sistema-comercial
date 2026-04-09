using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.CreateMarca;

public record CreateMarcaCommand(string Nombre) : IRequest<Result<MarcaDto>>;