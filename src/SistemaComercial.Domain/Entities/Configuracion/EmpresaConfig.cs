using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Configuracion;

public class EmpresaConfig : BaseEntity
{
    public string NombreEmpresa { get; set; } = string.Empty;
    public string NIT { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public decimal PorcentajeIVA { get; set; } = 12m;
    public bool IVAIncluidoEnPrecio { get; set; } = false;
    public string Moneda { get; set; } = "GTQ";
    public int DecimalesMoneda { get; set; } = 2;
    public bool PermitirInventarioNegativo { get; set; } = false;
    public decimal MontoMaxDescuentoSinAutorizacion { get; set; } = 0m;
    public decimal PorcentajeMaxDescuentoSinAutorizacion { get; set; } = 10m;
    public int DiasAlertaVencimientoProducto { get; set; } = 30;
    public string? RegimenFiscal { get; set; }
    public string? CertificadorFEL { get; set; }
}