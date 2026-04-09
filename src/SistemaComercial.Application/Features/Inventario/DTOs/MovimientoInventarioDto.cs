using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Application.Features.Inventario.DTOs;

public class MovimientoInventarioDto
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public string ProductoSKU { get; set; } = string.Empty;
    public int BodegaId { get; set; }
    public string BodegaNombre { get; set; } = string.Empty;
    public TipoMovimiento TipoMovimiento { get; set; }
    public string TipoMovimientoNombre => TipoMovimiento.ToString();
    public string? DocumentoTipo { get; set; }
    public string? DocumentoNumero { get; set; }
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoTotal { get; set; }
    public decimal SaldoResultante { get; set; }
    public decimal CostoPromedioResultante { get; set; }
    public string? Observacion { get; set; }
    public bool RequirioAutorizacion { get; set; }
    public string? BodegaDestinoNombre { get; set; }
}

public class AlertaStockDto
{
    public int ProductoId { get; set; }
    public string SKU { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string CategoriaNombre { get; set; } = string.Empty;
    public decimal StockTotal { get; set; }
    public decimal StockMinimo { get; set; }
    public TipoAlerta TipoAlerta { get; set; }
    public string TipoAlertaNombre => TipoAlerta.ToString();
}

public enum TipoAlerta
{
    SinStock = 1,
    StockCritico = 2,
    Sobrestock = 3
}