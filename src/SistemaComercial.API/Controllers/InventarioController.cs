using MediatR;
using Microsoft.AspNetCore.Mvc;
using SistemaComercial.API.Common;
using SistemaComercial.Application.Features.Inventario.Commands.AjustarInventario;
using SistemaComercial.Application.Features.Inventario.Commands.CreateCategoria;
using SistemaComercial.Application.Features.Inventario.Commands.CreateMarca;
using SistemaComercial.Application.Features.Inventario.Commands.CreateProducto;
using SistemaComercial.Application.Features.Inventario.Commands.RegistrarInventarioInicial;
using SistemaComercial.Application.Features.Inventario.Commands.TransferirInventario;
using SistemaComercial.Application.Features.Inventario.Commands.UpdateProducto;
using SistemaComercial.Application.Features.Inventario.Queries.BuscarProducto;
using SistemaComercial.Application.Features.Inventario.Queries.GetAlertasStock;
using SistemaComercial.Application.Features.Inventario.Queries.GetCategorias;
using SistemaComercial.Application.Features.Inventario.Queries.GetKardex;
using SistemaComercial.Application.Features.Inventario.Queries.GetMarcas;
using SistemaComercial.Application.Features.Inventario.Queries.GetProductoById;
using SistemaComercial.Application.Features.Inventario.Queries.GetProductos;
using SistemaComercial.Application.Features.Inventario.Queries.GetUnidadesMedida;
using SistemaComercial.Domain.Enums;

namespace SistemaComercial.API.Controllers;

public class InventarioController : BaseController
{
    // ── Categorías ─────────────────────────────────────────
    [HttpGet("categorias")]
    public async Task<IActionResult> GetCategorias([FromQuery] bool soloRaices = false)
        => ToResponse(await Mediator.Send(new GetCategoriasQuery(soloRaices)));

    [HttpPost("categorias")]
    public async Task<IActionResult> CreateCategoria([FromBody] CreateCategoriaCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    // ── Marcas ─────────────────────────────────────────────
    [HttpGet("marcas")]
    public async Task<IActionResult> GetMarcas()
        => ToResponse(await Mediator.Send(new GetMarcasQuery()));

    [HttpPost("marcas")]
    public async Task<IActionResult> CreateMarca([FromBody] CreateMarcaCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    // ── Unidades de Medida ─────────────────────────────────
    [HttpGet("unidades-medida")]
    public async Task<IActionResult> GetUnidadesMedida()
        => ToResponse(await Mediator.Send(new GetUnidadesMedidaQuery()));

    // ── Productos ──────────────────────────────────────────
    [HttpGet("productos")]
    public async Task<IActionResult> GetProductos(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] int? categoriaId = null,
        [FromQuery] int? marcaId = null,
        [FromQuery] EstadoProducto? estado = null,
        [FromQuery] bool? soloStockCritico = null)
        => ToResponse(await Mediator.Send(
            new GetProductosQuery(page, pageSize, search, categoriaId, marcaId, estado, soloStockCritico)));

    [HttpGet("productos/{id}")]
    public async Task<IActionResult> GetProducto(int id)
        => ToResponse(await Mediator.Send(new GetProductoByIdQuery(id)));

    [HttpPost("productos")]
    public async Task<IActionResult> CreateProducto([FromBody] CreateProductoCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    [HttpPut("productos/{id}")]
    public async Task<IActionResult> UpdateProducto(int id, [FromBody] UpdateProductoCommand cmd)
        => ToResponse(await Mediator.Send(cmd with { Id = id }));

    [HttpGet("productos/buscar")]
    public async Task<IActionResult> BuscarProducto([FromQuery] string q, [FromQuery] int? bodegaId = null)
        => ToResponse(await Mediator.Send(new BuscarProductoQuery(q, bodegaId)));

    [HttpGet("productos/{id}/kardex")]
    public async Task<IActionResult> GetKardex(
        int id,
        [FromQuery] int? bodegaId = null,
        [FromQuery] DateTime? desde = null,
        [FromQuery] DateTime? hasta = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
        => ToResponse(await Mediator.Send(new GetKardexQuery(id, bodegaId, desde, hasta, page, pageSize)));

    // ── Movimientos ────────────────────────────────────────
    [HttpPost("ajuste")]
    public async Task<IActionResult> AjustarInventario([FromBody] AjustarInventarioCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    [HttpPost("transferencia")]
    public async Task<IActionResult> TransferirInventario([FromBody] TransferirInventarioCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    [HttpPost("inventario-inicial")]
    public async Task<IActionResult> RegistrarInventarioInicial([FromBody] RegistrarInventarioInicialCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    // ── Alertas ────────────────────────────────────────────
    [HttpGet("alertas")]
    public async Task<IActionResult> GetAlertas()
        => ToResponse(await Mediator.Send(new GetAlertasStockQuery()));
}