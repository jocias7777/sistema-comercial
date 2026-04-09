using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Inventario;

public class ProductoComponente : BaseEntity
{
    public int ProductoKitId { get; set; }
    public Producto ProductoKit { get; set; } = null!;

    public int ProductoComponenteId { get; set; }
    public Producto Componente { get; set; } = null!;

    public decimal Cantidad { get; set; }
    public int UnidadMedidaId { get; set; }
    public UnidadMedida UnidadMedida { get; set; } = null!;
}