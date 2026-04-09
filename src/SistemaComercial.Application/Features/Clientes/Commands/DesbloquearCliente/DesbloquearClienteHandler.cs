using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Clientes.Commands.DesbloquearCliente;

public class DesbloquearClienteHandler : IRequestHandler<DesbloquearClienteCommand, Result>
{
    private readonly IAppDbContext _db;

    public DesbloquearClienteHandler(IAppDbContext db) => _db = db;

    public async Task<Result> Handle(DesbloquearClienteCommand cmd, CancellationToken ct)
    {
        var cliente = await _db.Clientes.FindAsync(new object[] { cmd.Id }, ct);
        if (cliente is null) return Result.Fail("Cliente no encontrado.");

        cliente.Estado = EstadoCliente.Activo;
        await _db.SaveChangesAsync(ct);
        return Result.Ok();
    }
}
