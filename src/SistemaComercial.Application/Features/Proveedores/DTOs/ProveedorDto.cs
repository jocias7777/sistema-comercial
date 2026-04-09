namespace SistemaComercial.Application.Features.Proveedores.DTOs;

public class ProveedorDto
{
    public int Id { get; set; }
    public string NIT { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? RazonSocial { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Contacto { get; set; }
    public int DiasCredito { get; set; }
    public string? CondicionesPago { get; set; }
    public bool Activo { get; set; }
    public DateTime CreatedAt { get; set; }
}
