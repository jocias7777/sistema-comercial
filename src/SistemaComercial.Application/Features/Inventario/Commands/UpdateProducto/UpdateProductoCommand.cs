using MediatR;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.UpdateProducto;

public record UpdateProductoCommand(
    int Id,
    string? CodigoBarras,
    string Nombre,
    string? Descripcion,
    int CategoriaId,
    int? MarcaId,
    int UnidadMedidaId,
    decimal PrecioCosto,
    decimal PrecioVenta,
    decimal PrecioMinimo,
    decimal StockMinimo,
    decimal StockMaximo,
    bool ControlaInventario,
    bool PermiteVentaNegativa,
    bool ManejaSeries,
    bool ManejaLotes,
    EstadoProducto Estado,
    DateTime? FechaVigenciaHasta
) : IRequest<Result>;