using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Configuracion;
using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Domain.Entities.Clientes;

public class Cliente : BaseEntity
{
    public string NIT { get; set; } = string.Empty;
    public bool EsConsumidorFinal { get; set; } = false;
    public string Nombre { get; set; } = string.Empty;
    public string? RazonSocial { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Celular { get; set; }
    public TipoCliente Tipo { get; set; } = TipoCliente.Individual;
    public SegmentoCliente Segmento { get; set; } = SegmentoCliente.Regular;

    // Crédito
    public bool TieneCredito { get; set; } = false;
    public decimal LimiteCredito { get; set; } = 0;
    public int DiasCredito { get; set; } = 0;
    public decimal SaldoPendiente { get; set; } = 0;
    public EstadoCliente Estado { get; set; } = EstadoCliente.Activo;

    // Lista de precio
    public int? ListaPrecioId { get; set; }
    public ListaPrecio? ListaPrecio { get; set; }

    // Historial
    public DateTime? UltimaCompra { get; set; }
    public decimal TotalComprasHistorico { get; set; } = 0;

    // Navegación
    public ICollection<ClienteDireccion> Direcciones { get; set; } = new List<ClienteDireccion>();
    public ICollection<ClienteContacto> Contactos { get; set; } = new List<ClienteContacto>();
}
