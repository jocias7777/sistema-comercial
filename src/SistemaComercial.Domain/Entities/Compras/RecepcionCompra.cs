using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Compras;

public class RecepcionCompra : BaseEntity
{
    public string NumeroRecepcion { get; set; } = string.Empty;
    public int OrdenCompraId { get; set; }
    public OrdenCompra OrdenCompra { get; set; } = null!;
    public DateTime FechaRecepcion { get; set; } = DateTime.UtcNow;
    public string? NumeroFacturaProveedor { get; set; }
    public bool EsRecepcionParcial { get; set; }
    public string? Observaciones { get; set; }
    public decimal TotalRecepcion { get; set; }
    public ICollection<RecepcionCompraLinea> Lineas { get; set; } = new List<RecepcionCompraLinea>();
}
