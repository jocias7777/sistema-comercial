using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Inventario;

namespace SistemaComercial.Domain.Entities.Compras;

public class RecepcionCompraLinea : BaseEntity
{
    public int RecepcionCompraId { get; set; }
    public RecepcionCompra RecepcionCompra { get; set; } = null!;
    public int OrdenCompraLineaId { get; set; }
    public OrdenCompraLinea OrdenCompraLinea { get; set; } = null!;
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public decimal CantidadRecibida { get; set; }
    public decimal CantidadOrdenada { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoTotal { get; set; }
    public decimal DiferenciaCantidad => CantidadOrdenada - CantidadRecibida;
    public decimal DiferenciaCosto { get; set; }
}
