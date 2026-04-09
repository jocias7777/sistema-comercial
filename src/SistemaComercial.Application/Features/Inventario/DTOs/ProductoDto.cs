using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Application.Features.Inventario.DTOs;

public class ProductoDto
{
    public int Id { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string? CodigoBarras { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }

    public int CategoriaId { get; set; }
    public string CategoriaNombre { get; set; } = string.Empty;

    public int? MarcaId { get; set; }
    public string? MarcaNombre { get; set; }

    public int UnidadMedidaId { get; set; }
    public string UnidadMedidaNombre { get; set; } = string.Empty;
    public string UnidadMedidaAbreviatura { get; set; } = string.Empty;

    public decimal PrecioCosto { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal PrecioMinimo { get; set; }
    public decimal CostoPromedio { get; set; }

    public decimal StockMinimo { get; set; }
    public decimal StockMaximo { get; set; }
    public bool ControlaInventario { get; set; }
    public bool PermiteVentaNegativa { get; set; }
    public bool ManejaSeries { get; set; }
    public bool ManejaLotes { get; set; }
    public bool EsKit { get; set; }

    public EstadoProducto Estado { get; set; }
    public string EstadoNombre => Estado.ToString();
    public DateTime? FechaVigenciaHasta { get; set; }

    // Stock calculado (suma de todas las bodegas)
    public decimal StockTotal { get; set; }
    public bool StockCritico => ControlaInventario && StockTotal <= StockMinimo && StockMinimo > 0;
    public bool SinStock => ControlaInventario && StockTotal <= 0;

    public List<StockBodegaDto> Stocks { get; set; } = new();
    public List<ComponenteDto> Componentes { get; set; } = new();

    public DateTime CreatedAt { get; set; }
}

public class StockBodegaDto
{
    public int BodegaId { get; set; }
    public string BodegaNombre { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal CantidadReservada { get; set; }
    public decimal CantidadDisponible { get; set; }
}

public class ComponenteDto
{
    public int ProductoComponenteId { get; set; }
    public string ComponenteNombre { get; set; } = string.Empty;
    public string ComponenteSKU { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public string UnidadMedida { get; set; } = string.Empty;
}