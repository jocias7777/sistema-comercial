using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.UpdateCliente;

public class UpdateClienteHandler : IRequestHandler<UpdateClienteCommand, Result>
{
    private readonly IAppDbContext _db;

    public UpdateClienteHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(UpdateClienteCommand cmd, CancellationToken ct)
    {
        var cliente = await _db.Clientes.FindAsync(new object[] { cmd.Id }, ct);
        if (cliente is null) return Result.Fail("Cliente no encontrado.");

        cliente.Nombre = cmd.Nombre;
        cliente.RazonSocial = cmd.RazonSocial;
        cliente.Email = cmd.Email;
        cliente.Telefono = cmd.Telefono;
        cliente.Celular = cmd.Celular;
        cliente.Tipo = cmd.Tipo;
        cliente.Segmento = cmd.Segmento;
        cliente.TieneCredito = cmd.TieneCredito;
        cliente.LimiteCredito = cmd.TieneCredito ? cmd.LimiteCredito : 0;
        cliente.DiasCredito = cmd.TieneCredito ? cmd.DiasCredito : 0;
        cliente.ListaPrecioId = cmd.ListaPrecioId;

        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
