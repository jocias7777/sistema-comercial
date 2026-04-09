using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.BloquearCliente;

public class BloquearClienteHandler : IRequestHandler<BloquearClienteCommand, Result>
{
    private readonly IAppDbContext _db;

    public BloquearClienteHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(BloquearClienteCommand cmd, CancellationToken ct)
    {
        var cliente = await _db.Clientes.FindAsync(new object[] { cmd.Id }, ct);
        if (cliente is null) return Result.Fail("Cliente no encontrado.");
        if (cliente.Estado == EstadoCliente.Bloqueado)
            return Result.Fail("El cliente ya está bloqueado.");

        cliente.Estado = EstadoCliente.Bloqueado;
        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
