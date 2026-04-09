using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Clientes;

public class ClienteDireccion : BaseEntity
{
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public string TipoDireccion { get; set; } = string.Empty; // Fiscal, Entrega, Oficina
    public string Direccion { get; set; } = string.Empty;
    public string? Departamento { get; set; }
    public string? Municipio { get; set; }
    public bool EsPrincipal { get; set; } = false;
}
