using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Common.Validators;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Queries.ValidarNit;

public class ValidarNitHandler : IRequestHandler<ValidarNitQuery, Result<ValidarNitResponseDto>>
{
    private readonly IAppDbContext _db;

    public ValidarNitHandler(IAppDbContext db) => _db = db;

    public async Task<Result<ValidarNitResponseDto>> Handle(ValidarNitQuery request, CancellationToken ct)
    {
        var nit = NitValidator.Normalizar(request.Nit);
        var valido = NitValidator.IsValid(nit);

        if (!valido)
            return Result<ValidarNitResponseDto>.Ok(new ValidarNitResponseDto
            {
                Valido = false,
                Mensaje = "NIT inválido. Formato esperado: XXXXXXXX-X o CF"
            });

        var clienteExistente = await _db.Clientes
            .Where(c => c.NIT == nit)
            .Select(c => new { c.Id, c.Nombre })
            .FirstOrDefaultAsync(ct);

        return Result<ValidarNitResponseDto>.Ok(new ValidarNitResponseDto
        {
            Valido = true,
            Existe = clienteExistente != null,
            ClienteExistenteId = clienteExistente?.Id,
            ClienteExistenteNombre = clienteExistente?.Nombre,
            Mensaje = clienteExistente != null
                ? $"NIT válido — ya registrado como: {clienteExistente.Nombre}"
                : "NIT válido"
        });
    }
}
