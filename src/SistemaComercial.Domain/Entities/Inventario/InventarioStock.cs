using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Configuracion;

namespace SistemaComercial.Domain.Entities.Inventario;

public class InventarioStock : BaseEntity
{
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    public int BodegaId { get; set; }
    public Bodega Bodega { get; set; } = null!;

    public decimal Cantidad { get; set; } = 0;
    public decimal CantidadReservada { get; set; } = 0;
    public decimal CantidadDisponible => Cantidad - CantidadReservada;
}