using MediatR;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Common.Validators;
using SistemaComercial.Application.Features.Proveedores.DTOs;
using SistemaComercial.Domain.Entities.Proveedores;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Proveedores.Commands.CreateProveedor;

public class CreateProveedorHandler : IRequestHandler<CreateProveedorCommand, Result<ProveedorDto>>
{
    private readonly IAppDbContext _db;

    public CreateProveedorHandler(IAppDbContext db) => _db = db;

    public async Task<Result<ProveedorDto>> Handle(CreateProveedorCommand cmd, CancellationToken ct)
    {
        var nit = NitValidator.Normalizar(cmd.NIT);
        if (!NitValidator.IsValid(nit))
            return Result<ProveedorDto>.Fail("NIT inválido.");

        var proveedor = new Proveedor
        {
            NIT = nit,
            Nombre = cmd.Nombre,
            RazonSocial = cmd.RazonSocial,
            Email = cmd.Email,
            Telefono = cmd.Telefono,
            Contacto = cmd.Contacto,
            DiasCredito = cmd.DiasCredito,
            CondicionesPago = cmd.CondicionesPago,
            Activo = true
        };

        _db.Proveedores.Add(proveedor);
        await _db.SaveChangesAsync(ct);

        return Result<ProveedorDto>.Ok(new ProveedorDto
        {
            Id = proveedor.Id,
            NIT = proveedor.NIT,
            Nombre = proveedor.Nombre,
            RazonSocial = proveedor.RazonSocial,
            Email = proveedor.Email,
            Telefono = proveedor.Telefono,
            Contacto = proveedor.Contacto,
            DiasCredito = proveedor.DiasCredito,
            CondicionesPago = proveedor.CondicionesPago,
            Activo = proveedor.Activo,
            CreatedAt = proveedor.CreatedAt
        });
    }
}
