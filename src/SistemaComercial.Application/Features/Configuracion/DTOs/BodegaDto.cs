namespace SistemaComercial.Application.Features.Configuracion.DTOs;

public class BodegaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int SucursalId { get; set; }
    public string SucursalNombre { get; set; } = string.Empty;
    public bool EsPrincipal { get; set; }
    public bool Activa { get; set; }
}