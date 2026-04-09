using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Application.Features.Compras.DTOs;

public class OrdenCompraDto
{
    public int Id { get; set; }
    public string NumeroOC { get; set; } = string.Empty;
    public int ProveedorId { get; set; }
    public string ProveedorNombre { get; set; } = string.Empty;
    public string ProveedorNIT { get; set; } = string.Empty;
    public int SucursalId { get; set; }
    public string SucursalNombre { get; set; } = string.Empty;
    public int BodegaDestinoId { get; set; }
    public string BodegaDestinoNombre { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public DateTime? FechaEsperada { get; set; }
    public EstadoOC Estado { get; set; }
    public string EstadoNombre => Estado.ToString();
    public decimal Subtotal { get; set; }
    public decimal TotalIVA { get; set; }
    public decimal Total { get; set; }
    public string? Observaciones { get; set; }
    public string? AprobadoPorNombre { get; set; }
    public DateTime? FechaAprobacion { get; set; }
    public string? MotivoAnulacion { get; set; }
    public List<OrdenCompraLineaDto> Lineas { get; set; } = new();
    public List<RecepcionCompraDto> Recepciones { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class OrdenCompraResumenDto
{
    public int Id { get; set; }
    public string NumeroOC { get; set; } = string.Empty;
    public string ProveedorNombre { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public DateTime? FechaEsperada { get; set; }
    public EstadoOC Estado { get; set; }
    public string EstadoNombre => Estado.ToString();
    public decimal Total { get; set; }
    public int TotalLineas { get; set; }
    public bool TieneRecepciones { get; set; }
}

public class OrdenCompraLineaDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public string ProductoSKU { get; set; } = string.Empty;
    public string UnidadMedida { get; set; } = string.Empty;
    public decimal CantidadOrdenada { get; set; }
    public decimal CantidadRecibida { get; set; }
    public decimal CantidadPendiente { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
    public bool Completa { get; set; }
}

public class RecepcionCompraDto
{
    public int Id { get; set; }
    public string NumeroRecepcion { get; set; } = string.Empty;
    public DateTime FechaRecepcion { get; set; }
    public string? NumeroFacturaProveedor { get; set; }
    public bool EsRecepcionParcial { get; set; }
    public decimal TotalRecepcion { get; set; }
    public string? Observaciones { get; set; }
    public List<RecepcionCompraLineaDto> Lineas { get; set; } = new();
}

public class RecepcionCompraLineaDto
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public string ProductoNombre { get; set; } = string.Empty;
    public decimal CantidadOrdenada { get; set; }
    public decimal CantidadRecibida { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal CostoTotal { get; set; }
    public decimal DiferenciaCantidad { get; set; }
}
