using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Seguridad;

namespace SistemaComercial.Domain.Entities.Configuracion;

public class Sucursal : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Direccion { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public bool EsPrincipal { get; set; } = false;
    public bool Activa { get; set; } = true;
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}