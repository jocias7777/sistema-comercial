using SistemaComercial.Domain.Common;
using SistemaComercial.Domain.Enums;

namespace SistemaComercial.Domain.Entities.Configuracion;

public class ListaPrecio : BaseEntity
{
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public TipoListaPrecio Tipo { get; set; } = TipoListaPrecio.General;
    public bool EsPredeterminada { get; set; } = false;
    public DateTime? VigenciaDesde { get; set; }
    public DateTime? VigenciaHasta { get; set; }
    public bool Activa { get; set; } = true;
}