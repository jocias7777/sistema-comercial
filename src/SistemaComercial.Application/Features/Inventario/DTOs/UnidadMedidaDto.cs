namespace SistemaComercial.Application.Features.Inventario.DTOs;

public class UnidadMedidaDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Abreviatura { get; set; } = string.Empty;
    public bool Activa { get; set; }
}