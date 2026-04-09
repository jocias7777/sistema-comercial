using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Clientes;

public class ClienteContacto : BaseEntity
{
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public string Nombre { get; set; } = string.Empty;
    public string? Cargo { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public bool EsPrincipal { get; set; } = false;
}
