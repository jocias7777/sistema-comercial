using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Common.Validators;
using SistemaComercial.Application.Features.Clientes.DTOs;
using SistemaComercial.Domain.Entities.Clientes;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.CreateCliente;

public class CreateClienteHandler : IRequestHandler<CreateClienteCommand, Result<ClienteDto>>
{
    private readonly IAppDbContext _db;

    public CreateClienteHandler(IAppDbContext db) => _db = db;

    public async Task<Result<ClienteDto>> Handle(CreateClienteCommand cmd, CancellationToken ct)
    {
        var nit = NitValidator.Normalizar(cmd.NIT);

        if (!NitValidator.IsValid(nit))
            return Result<ClienteDto>.Fail("NIT inválido. Verifique el formato.");

        // Verificar duplicado (excepto CF que puede tener múltiples)
        if (nit != "CF" && await _db.Clientes.AnyAsync(c => c.NIT == nit, ct))
            return Result<ClienteDto>.Fail($"Ya existe un cliente con el NIT {nit}.");

        var cliente = new Cliente
        {
            NIT = nit,
            EsConsumidorFinal = cmd.EsConsumidorFinal || nit == "CF",
            Nombre = cmd.Nombre,
            RazonSocial = cmd.RazonSocial,
            Email = cmd.Email,
            Telefono = cmd.Telefono,
            Celular = cmd.Celular,
            Tipo = cmd.Tipo,
            Segmento = cmd.Segmento,
            TieneCredito = cmd.TieneCredito,
            LimiteCredito = cmd.TieneCredito ? cmd.LimiteCredito : 0,
            DiasCredito = cmd.TieneCredito ? cmd.DiasCredito : 0,
            ListaPrecioId = cmd.ListaPrecioId,
            Estado = Domain.Enums.EstadoCliente.Activo
        };

        _db.Clientes.Add(cliente);
        await _db.SaveChangesAsync(ct);

        // Agregar direcciones
        if (cmd.Direcciones?.Any() == true)
        {
            foreach (var dir in cmd.Direcciones)
            {
                _db.ClienteDirecciones.Add(new ClienteDireccion
                {
                    ClienteId = cliente.Id,
                    TipoDireccion = dir.TipoDireccion,
                    Direccion = dir.Direccion,
                    Departamento = dir.Departamento,
                    Municipio = dir.Municipio,
                    EsPrincipal = dir.EsPrincipal
                });
            }
            await _db.SaveChangesAsync(ct);
        }

        return Result<ClienteDto>.Ok(new ClienteDto
        {
            Id = cliente.Id,
            NIT = cliente.NIT,
            EsConsumidorFinal = cliente.EsConsumidorFinal,
            Nombre = cliente.Nombre,
            RazonSocial = cliente.RazonSocial,
            Email = cliente.Email,
            Telefono = cliente.Telefono,
            Celular = cliente.Celular,
            Tipo = cliente.Tipo,
            Segmento = cliente.Segmento,
            TieneCredito = cliente.TieneCredito,
            LimiteCredito = cliente.LimiteCredito,
            DiasCredito = cliente.DiasCredito,
            SaldoPendiente = 0,
            Estado = cliente.Estado,
            ListaPrecioId = cliente.ListaPrecioId,
            CreatedAt = cliente.CreatedAt
        });
    }
}
