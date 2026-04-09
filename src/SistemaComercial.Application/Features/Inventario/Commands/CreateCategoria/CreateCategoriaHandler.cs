using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Domain.Entities.Inventario;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.CreateCategoria;

public class CreateCategoriaHandler : IRequestHandler<CreateCategoriaCommand, Result<CategoriaDto>>
{
    private readonly IAppDbContext _db;

    public CreateCategoriaHandler(IAppDbContext db) => _db = db;

    public async Task<Result<CategoriaDto>> Handle(CreateCategoriaCommand cmd, CancellationToken ct)
    {
        var categoria = new Categoria
        {
            Nombre = cmd.Nombre,
            Descripcion = cmd.Descripcion,
            CategoriaPadreId = cmd.CategoriaPadreId,
            Activa = true
        };

        _db.Categorias.Add(categoria);
        await _db.SaveChangesAsync(ct);

        return Result<CategoriaDto>.Ok(new CategoriaDto
        {
            Id = categoria.Id,
            Nombre = categoria.Nombre,
            Descripcion = categoria.Descripcion,
            CategoriaPadreId = categoria.CategoriaPadreId,
            Activa = categoria.Activa
        });
    }
}