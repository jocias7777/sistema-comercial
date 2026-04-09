using SistemaComercial.Domain.Common;

namespace SistemaComercial.Domain.Entities.Inventario;

public class UnidadMedida : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Abreviatura { get; set; } = string.Empty;
    public bool Activa { get; set; } = true;
}