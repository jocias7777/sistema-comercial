using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Inventario;

public class Categoria : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public int? CategoriaPadreId { get; set; }
    public Categoria? CategoriaPadre { get; set; }
    public ICollection<Categoria> Subcategorias { get; set; } = new List<Categoria>();
    public bool Activa { get; set; } = true;
}