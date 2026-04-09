using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Inventario;

namespace SistemaComercial.Domain.Entities.Compras;

public class OrdenCompraLinea : BaseEntity
{
    public int OrdenCompraId { get; set; }
    public OrdenCompra OrdenCompra { get; set; } = null!;
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public decimal CantidadOrdenada { get; set; }
    public decimal CantidadRecibida { get; set; } = 0;
    public decimal CantidadPendiente => CantidadOrdenada - CantidadRecibida;
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public bool Completa => CantidadRecibida >= CantidadOrdenada;
}
