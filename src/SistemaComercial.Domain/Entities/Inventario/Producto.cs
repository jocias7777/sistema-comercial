using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Domain.Entities.Inventario;

public class Producto : BaseEntity
{
    public string SKU { get; set; } = string.Empty;
    public string? CodigoBarras { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public int CategoriaId { get; set; }
    public Categoria Categoria { get; set; } = null!;

    public int? MarcaId { get; set; }
    public Marca? Marca { get; set; }

    public int UnidadMedidaId { get; set; }
    public UnidadMedida UnidadMedida { get; set; } = null!;

    // Precios
    public decimal PrecioCosto { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal PrecioMinimo { get; set; }
    public decimal CostoPromedio { get; set; }

    // Control de stock
    public decimal StockMinimo { get; set; } = 0;
    public decimal StockMaximo { get; set; } = 0;
    public bool ControlaInventario { get; set; } = true;
    public bool PermiteVentaNegativa { get; set; } = false;
    public bool ManejaSeries { get; set; } = false;
    public bool ManejaLotes { get; set; } = false;
    public bool EsKit { get; set; } = false;

    // Estado
    public EstadoProducto Estado { get; set; } = EstadoProducto.Activo;
    public DateTime? FechaVigenciaHasta { get; set; }

    // Navegación
    public ICollection<ProductoComponente> Componentes { get; set; } = new List<ProductoComponente>();
    public ICollection<InventarioStock> Stocks { get; set; } = new List<InventarioStock>();
    public ICollection<MovimientoInventario> Movimientos { get; set; } = new List<MovimientoInventario>();
}