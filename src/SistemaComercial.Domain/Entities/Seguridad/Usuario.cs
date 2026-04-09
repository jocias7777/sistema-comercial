using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Entities.Configuracion;

namespace SistemaComercial.Domain.Entities.Seguridad;

public class Usuario : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PIN { get; set; }
    public int RolId { get; set; }
    public Rol Rol { get; set; } = null!;
    public int? SucursalId { get; set; }
    public Sucursal? Sucursal { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime? UltimoAcceso { get; set; }
    public int IntentosLogin { get; set; } = 0;
    public DateTime? BloqueadoHasta { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiry { get; set; }
}