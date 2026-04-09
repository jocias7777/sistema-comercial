using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Configuracion;
using SistemaComercial.Domain.Entities.Proveedores;
using SistemaComercial.Domain.Entities.Seguridad;
using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Domain.Entities.Compras;

public class OrdenCompra : BaseEntity
{
    public string NumeroOC { get; set; } = string.Empty;
    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;
    public int SucursalId { get; set; }
    public Sucursal Sucursal { get; set; } = null!;
    public int BodegaDestinoId { get; set; }
    public Bodega BodegaDestino { get; set; } = null!;
    public DateTime FechaEmision { get; set; } = DateTime.UtcNow;
    public DateTime? FechaEsperada { get; set; }
    public EstadoOC Estado { get; set; } = EstadoOC.Borrador;
    public decimal Subtotal { get; set; }
    public decimal TotalIVA { get; set; }
    public decimal Total { get; set; }
    public string? Observaciones { get; set; }
    public int? AprobadoPorId { get; set; }
    public Usuario? AprobadoPor { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public string? MotivoAnulacion { get; set; }
    public ICollection<OrdenCompraLinea> Lineas { get; set; } = new List<OrdenCompraLinea>();
    public ICollection<RecepcionCompra> Recepciones { get; set; } = new List<RecepcionCompra>();
}
