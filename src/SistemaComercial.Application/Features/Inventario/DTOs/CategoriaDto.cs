namespace SistemaComercial.Application.Features.Inventario.DTOs;

public class CategoriaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int? CategoriaPadreId { get; set; }
    public string? CategoriaPadreNombre { get; set; }
    public bool Activa { get; set; }
    public List<CategoriaDto> Subcategorias { get; set; } = new();
}