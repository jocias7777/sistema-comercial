using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Configuracion;

public class Bodega : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int SucursalId { get; set; }
    public Sucursal Sucursal { get; set; } = null!;
    public bool EsPrincipal { get; set; } = false;
    public bool Activa { get; set; } = true;
}