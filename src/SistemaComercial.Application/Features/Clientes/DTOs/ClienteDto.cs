using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Application.Features.Clientes.DTOs;

public class ClienteDto
{
    public int Id { get; set; }
    public string NIT { get; set; } = string.Empty;
    public bool EsConsumidorFinal { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? RazonSocial { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Celular { get; set; }
    public TipoCliente Tipo { get; set; }
    public string TipoNombre => Tipo.ToString();
    public SegmentoCliente Segmento { get; set; }
    public string SegmentoNombre => Segmento.ToString();
    public bool TieneCredito { get; set; }
    public decimal LimiteCredito { get; set; }
    public int DiasCredito { get; set; }
    public decimal SaldoPendiente { get; set; }
    public decimal CreditoDisponible => LimiteCredito - SaldoPendiente;
    public EstadoCliente Estado { get; set; }
    public string EstadoNombre => Estado.ToString();
    public int? ListaPrecioId { get; set; }
    public string? ListaPrecioNombre { get; set; }
    public DateTime? UltimaCompra { get; set; }
    public decimal TotalComprasHistorico { get; set; }
    public List<ClienteDireccionDto> Direcciones { get; set; } = new();
    public List<ClienteContactoDto> Contactos { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class ClienteDireccionDto
{
    public int Id { get; set; }
    public string TipoDireccion { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string? Departamento { get; set; }
    public string? Municipio { get; set; }
    public bool EsPrincipal { get; set; }
}

public class ClienteContactoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Cargo { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public bool EsPrincipal { get; set; }
}

public class ClienteResumenDto
{
    public int Id { get; set; }
    public string NIT { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public SegmentoCliente Segmento { get; set; }
    public string SegmentoNombre => Segmento.ToString();
    public EstadoCliente Estado { get; set; }
    public string EstadoNombre => Estado.ToString();
    public bool TieneCredito { get; set; }
    public decimal LimiteCredito { get; set; }
    public decimal SaldoPendiente { get; set; }
    public DateTime? UltimaCompra { get; set; }
}
