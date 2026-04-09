using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Compras.DTOs;
using SistemaComercial.Domain.Entities.Compras;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Compras.Commands.CreateOrdenCompra;

public class CreateOrdenCompraHandler
    : IRequestHandler<CreateOrdenCompraCommand, Result<OrdenCompraDto>>
{
    private readonly IAppDbContext _db;

    public CreateOrdenCompraHandler(IAppDbContext db) => _db = db;

    public async Task<Result<OrdenCompraDto>> Handle(
        CreateOrdenCompraCommand cmd, CancellationToken ct)
    {
        if (!cmd.Lineas.Any())
            return Result<OrdenCompraDto>.Fail("La orden debe tener al menos una línea.");

        var proveedor = await _db.Proveedores.FindAsync(new object[] { cmd.ProveedorId }, ct);
        if (proveedor is null)
            return Result<OrdenCompraDto>.Fail("Proveedor no encontrado.");

        var bodega = await _db.Bodegas.FindAsync(new object[] { cmd.BodegaDestinoId }, ct);
        if (bodega is null)
            return Result<OrdenCompraDto>.Fail("Bodega no encontrada.");

        var config = await _db.EmpresaConfigs.FirstOrDefaultAsync(ct);
        var pctIVA = config?.PorcentajeIVA ?? 12m;

        var ultimaOC = await _db.OrdenesCompra
            .OrderByDescending(o => o.Id)
            .Select(o => o.Id)
            .FirstOrDefaultAsync(ct);
        var numeroOC = $"OC-{DateTime.UtcNow:yyyy}-{(ultimaOC + 1):D5}";

        decimal subtotal = cmd.Lineas.Sum(l => l.CantidadOrdenada * l.PrecioUnitario);
        decimal totalIVA = Math.Round(subtotal * (pctIVA / 100), 2);
        decimal total = subtotal + totalIVA;

        var orden = new OrdenCompra
        {
            NumeroOC = numeroOC,
            ProveedorId = cmd.ProveedorId,
            SucursalId = cmd.SucursalId,
            BodegaDestinoId = cmd.BodegaDestinoId,
            FechaEmision = DateTime.UtcNow,
            FechaEsperada = cmd.FechaEsperada,
            Estado = EstadoOC.Borrador,
            Subtotal = subtotal,
            TotalIVA = totalIVA,
            Total = total,
            Observaciones = cmd.Observaciones
        };

        _db.OrdenesCompra.Add(orden);
        await _db.SaveChangesAsync(ct);

        foreach (var linea in cmd.Lineas)
        {
            _db.OrdenCompraLineas.Add(new OrdenCompraLinea
            {
                OrdenCompraId = orden.Id,
                ProductoId = linea.ProductoId,
                CantidadOrdenada = linea.CantidadOrdenada,
                PrecioUnitario = linea.PrecioUnitario,
                Subtotal = linea.CantidadOrdenada * linea.PrecioUnitario
            });
        }

        await _db.SaveChangesAsync(ct);

        return Result<OrdenCompraDto>.Ok(new OrdenCompraDto
        {
            Id = orden.Id,
            NumeroOC = orden.NumeroOC,
            ProveedorId = orden.ProveedorId,
            ProveedorNombre = proveedor.Nombre,
            ProveedorNIT = proveedor.NIT,
            SucursalId = orden.SucursalId,
            BodegaDestinoId = orden.BodegaDestinoId,
            BodegaDestinoNombre = bodega.Nombre,
            FechaEmision = orden.FechaEmision,
            FechaEsperada = orden.FechaEsperada,
            Estado = orden.Estado,
            Subtotal = orden.Subtotal,
            TotalIVA = orden.TotalIVA,
            Total = orden.Total,
            Observaciones = orden.Observaciones,
            CreatedAt = orden.CreatedAt
        });
    }
}
