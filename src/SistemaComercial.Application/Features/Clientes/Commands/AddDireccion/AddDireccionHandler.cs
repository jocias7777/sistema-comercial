using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Clientes.DTOs;
using SistemaComercial.Domain.Entities.Clientes;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.AddDireccion;

public class AddDireccionHandler : IRequestHandler<AddDireccionCommand, Result<ClienteDireccionDto>>
{
    private readonly IAppDbContext _db;

    public AddDireccionHandler(IAppDbContext db) => _db = db;

    public async Task<Result<ClienteDireccionDto>> Handle(AddDireccionCommand cmd, CancellationToken ct)
    {
        var cliente = await _db.Clientes.FindAsync(new object[] { cmd.ClienteId }, ct);
        if (cliente is null) return Result<ClienteDireccionDto>.Fail("Cliente no encontrado.");

        // Si es principal, quitar principal anterior
        if (cmd.EsPrincipal)
        {
            var anteriores = await _db.ClienteDirecciones
                .Where(d => d.ClienteId == cmd.ClienteId && d.EsPrincipal)
                .ToListAsync(ct);
            foreach (var a in anteriores) a.EsPrincipal = false;
        }

        var direccion = new ClienteDireccion
        {
            ClienteId = cmd.ClienteId,
            TipoDireccion = cmd.TipoDireccion,
            Direccion = cmd.Direccion,
            Departamento = cmd.Departamento,
            Municipio = cmd.Municipio,
            EsPrincipal = cmd.EsPrincipal
        };

        _db.ClienteDirecciones.Add(direccion);
        await _db.SaveChangesAsync(ct);

        return Result<ClienteDireccionDto>.Ok(new ClienteDireccionDto
        {
            Id = direccion.Id,
            TipoDireccion = direccion.TipoDireccion,
            Direccion = direccion.Direccion,
            Departamento = direccion.Departamento,
            Municipio = direccion.Municipio,
            EsPrincipal = direccion.EsPrincipal
        });
    }
}
