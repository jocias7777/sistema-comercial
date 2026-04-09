using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Proveedores;

public class Proveedor : BaseEntity
{
    public string NIT { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? RazonSocial { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Contacto { get; set; }
    public int DiasCredito { get; set; } = 0;
    public string? CondicionesPago { get; set; }
    public bool Activo { get; set; } = true;
    public ICollection<ProveedorProducto> ProductosProveedor { get; set; } = new List<ProveedorProducto>();
}
