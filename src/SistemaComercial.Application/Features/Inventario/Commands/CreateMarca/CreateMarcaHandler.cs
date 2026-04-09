using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.CreateMarca;

public class CreateMarcaHandler : IRequestHandler<CreateMarcaCommand, Result<MarcaDto>>
{
    private readonly IAppDbContext _db;

    public CreateMarcaHandler(IAppDbContext db) => _db = db;

    public async Task<Result<MarcaDto>> Handle(CreateMarcaCommand cmd, CancellationToken ct)
    {
        var marca = new Marca { Nombre = cmd.Nombre, Activa = true };
        _db.Marcas.Add(marca);
        await _db.SaveChangesAsync(ct);

        return Result<MarcaDto>.Ok(new MarcaDto { Id = marca.Id, Nombre = marca.Nombre, Activa = true });
    }
}