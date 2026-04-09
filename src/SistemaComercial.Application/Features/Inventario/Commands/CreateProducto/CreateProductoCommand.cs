using MediatR;
using SistemaComercial.Application.Features.Inventario.DTOs;
using SistemaComercial.Domain.Enums;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Inventario.Commands.CreateProducto;

public record CreateProductoCommand(
    string? SKU,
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
    bool EsKit,
    EstadoProducto Estado,
    DateTime? FechaVigenciaHasta,
    List<CreateComponenteDto>? Componentes
) : IRequest<Result<ProductoDto>>;

public record CreateComponenteDto(
    int ProductoComponenteId,
    decimal Cantidad,
    int UnidadMedidaId
);