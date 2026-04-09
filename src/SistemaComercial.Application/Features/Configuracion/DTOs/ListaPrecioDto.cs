using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Application.Features.Configuracion.DTOs;

public class ListaPrecioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public TipoListaPrecio Tipo { get; set; }
    public string TipoNombre => Tipo.ToString();
    public bool EsPredeterminada { get; set; }
    public DateTime? VigenciaDesde { get; set; }
    public DateTime? VigenciaHasta { get; set; }
    public bool Activa { get; set; }
}