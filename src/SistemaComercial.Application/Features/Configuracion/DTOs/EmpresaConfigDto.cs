namespace SistemaComercial.Application.Features.Configuracion.DTOs;

public class EmpresaConfigDto
{
    public int Id { get; set; }
    public string NombreEmpresa { get; set; } = string.Empty;
    public string NIT { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public decimal PorcentajeIVA { get; set; }
    public bool IVAIncluidoEnPrecio { get; set; }
    public string Moneda { get; set; } = string.Empty;
    public int DecimalesMoneda { get; set; }
    public bool PermitirInventarioNegativo { get; set; }
    public decimal MontoMaxDescuentoSinAutorizacion { get; set; }
    public decimal PorcentajeMaxDescuentoSinAutorizacion { get; set; }
    public int DiasAlertaVencimientoProducto { get; set; }
}