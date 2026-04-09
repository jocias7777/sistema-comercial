using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Configuracion;
using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Domain.Entities.Inventario;

public class MovimientoInventario : BaseEntity
{
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;

    public int BodegaId { get; set; }
    public Bodega Bodega { get; set; } = null!;

    public TipoMovimiento TipoMovimiento { get; set; }

    public string? DocumentoTipo { get; set; }
    public int? DocumentoId { get; set; }
    public string? DocumentoNumero { get; set; }

    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoTotal { get; set; }
    public decimal SaldoResultante { get; set; }
    public decimal CostoPromedioResultante { get; set; }

    public string? Observacion { get; set; }
    public bool RequirioAutorizacion { get; set; } = false;
    public int? AutorizadoPorId { get; set; }
    public string? JustificacionInventarioNegativo { get; set; }

    public int? BodegaDestinoId { get; set; }
    public Bodega? BodegaDestino { get; set; }
}