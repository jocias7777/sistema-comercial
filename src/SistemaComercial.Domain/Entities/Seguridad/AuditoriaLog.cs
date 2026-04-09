namespace SistemaComercial.Domain.Entities.Seguridad;

public class AuditoriaLog
{
    public long Id { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public int UsuarioId { get; set; }
    public string UsuarioNombre { get; set; } = string.Empty;
    public string Modulo { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;
    public string EntidadTipo { get; set; } = string.Empty;
    public int? EntidadId { get; set; }
    public string? DatosAnteriores { get; set; }
    public string? DatosNuevos { get; set; }
    public string? IP { get; set; }
    public bool RequirioAutorizacion { get; set; } = false;
    public int? AutorizadoPorId { get; set; }
}