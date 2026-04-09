using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Proveedores;

public class ProveedorProducto : BaseEntity
{
    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;
    public int ProductoId { get; set; }
    public decimal PrecioUltimo { get; set; }
    public decimal PrecioPromedio { get; set; }
    public DateTime FechaUltimaCompra { get; set; }
    public string? CodigoProveedor { get; set; }
}
