using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Clientes.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Queries.GetClienteById;

public class GetClienteByIdHandler : IRequestHandler<GetClienteByIdQuery, Result<ClienteDto>>
{
    private readonly IAppDbContext _db;

    public GetClienteByIdHandler(IAppDbContext db) => _db = db;

    public async Task<Result<ClienteDto>> Handle(GetClienteByIdQuery request, CancellationToken ct)
    {
        var c = await _db.Clientes
            .Include(x => x.ListaPrecio)
            .Include(x => x.Direcciones)
            .Include(x => x.Contactos)
            .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

        if (c is null)
            return Result<ClienteDto>.Fail("Cliente no encontrado.");

        return Result<ClienteDto>.Ok(MapToDto(c));
    }

    private static ClienteDto MapToDto(Domain.Entities.Clientes.Cliente c) => new()
    {
        Id = c.Id,
        NIT = c.NIT,
        EsConsumidorFinal = c.EsConsumidorFinal,
        Nombre = c.Nombre,
        RazonSocial = c.RazonSocial,
        Email = c.Email,
        Telefono = c.Telefono,
        Celular = c.Celular,
        Tipo = c.Tipo,
        Segmento = c.Segmento,
        TieneCredito = c.TieneCredito,
        LimiteCredito = c.LimiteCredito,
        DiasCredito = c.DiasCredito,
        SaldoPendiente = c.SaldoPendiente,
        Estado = c.Estado,
        ListaPrecioId = c.ListaPrecioId,
        ListaPrecioNombre = c.ListaPrecio?.Nombre,
        UltimaCompra = c.UltimaCompra,
        TotalComprasHistorico = c.TotalComprasHistorico,
        CreatedAt = c.CreatedAt,
        Direcciones = c.Direcciones.Select(d => new ClienteDireccionDto
        {
            Id = d.Id,
            TipoDireccion = d.TipoDireccion,
            Direccion = d.Direccion,
            Departamento = d.Departamento,
            Municipio = d.Municipio,
            EsPrincipal = d.EsPrincipal
        }).ToList(),
        Contactos = c.Contactos.Select(ct => new ClienteContactoDto
        {
            Id = ct.Id,
            Nombre = ct.Nombre,
            Cargo = ct.Cargo,
            Email = ct.Email,
            Telefono = ct.Telefono,
            EsPrincipal = ct.EsPrincipal
        }).ToList()
    };
}
