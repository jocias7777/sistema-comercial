using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Seguridad;

public class Rol : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
}