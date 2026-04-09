using MediatR;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Queries.ValidarNit;

public record ValidarNitQuery(string Nit) : IRequest<Result<ValidarNitResponseDto>>;

public class ValidarNitResponseDto
{
    public bool Valido { get; set; }
    public bool Existe { get; set; }
    public int? ClienteExistenteId { get; set; }
    public string? ClienteExistenteNombre { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}
