using Microsoft.AspNetCore.Mvc;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Compras.Commands.AnularOrdenCompra;
using SistemaComercial.Application.Features.Compras.Commands.AprobarOrdenCompra;
using SistemaComercial.Application.Features.Compras.Commands.CreateOrdenCompra;
using SistemaComercial.Application.Features.Compras.Commands.RegistrarRecepcion;
using SistemaComercial.Application.Features.Compras.Commands.SolicitarAprobacion;
using SistemaComercial.Application.Features.Compras.Commands.UpdateOrdenCompra;
using SistemaComercial.Application.Features.Compras.Queries.GetOrdenCompraById;
using SistemaComercial.Application.Features.Compras.Queries.GetOrdenesCompra;
using SistemaComercial.Domain.Enums;

namespace SistemaComercial.API.Controllers;

public class ComprasController : BaseController
{
    private readonly ICurrentUserService _currentUser;

    public ComprasController(ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    [HttpGet("ordenes-compra")]
    public async Task<IActionResult> GetOrdenes(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] EstadoOC? estado = null,
        [FromQuery] int? proveedorId = null,
        [FromQuery] DateTime? desde = null,
        [FromQuery] DateTime? hasta = null)
        => ToResponse(await Mediator.Send(
            new GetOrdenesCompraQuery(page, pageSize, estado, proveedorId, desde, hasta)));

    [HttpGet("ordenes-compra/{id}")]
    public async Task<IActionResult> GetOrden(int id)
        => ToResponse(await Mediator.Send(new GetOrdenCompraByIdQuery(id)));

    [HttpPost("ordenes-compra")]
    public async Task<IActionResult> CreateOrden([FromBody] CreateOrdenCompraCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    [HttpPut("ordenes-compra/{id}")]
    public async Task<IActionResult> UpdateOrden(int id, [FromBody] UpdateOrdenCompraCommand cmd)
        => ToResponse(await Mediator.Send(cmd with { Id = id }));

    [HttpPost("ordenes-compra/{id}/solicitar-aprobacion")]
    public async Task<IActionResult> SolicitarAprobacion(int id)
        => ToResponse(await Mediator.Send(new SolicitarAprobacionCommand(id)));

    [HttpPost("ordenes-compra/{id}/aprobar")]
    public async Task<IActionResult> Aprobar(int id)
        => ToResponse(await Mediator.Send(
            new AprobarOrdenCompraCommand(id, _currentUser.UserId)));

    [HttpPost("ordenes-compra/{id}/anular")]
    public async Task<IActionResult> Anular(int id, [FromBody] AnularOrdenCompraCommand cmd)
        => ToResponse(await Mediator.Send(cmd with { OrdenCompraId = id }));

    [HttpPost("ordenes-compra/{id}/recepciones")]
    public async Task<IActionResult> RegistrarRecepcion(
        int id, [FromBody] RegistrarRecepcionCommand cmd)
        => ToResponse(await Mediator.Send(cmd with { OrdenCompraId = id }));

    [HttpGet("ordenes-compra/{id}/recepciones")]
    public async Task<IActionResult> GetRecepciones(int id)
    {
        var orden = await Mediator.Send(new GetOrdenCompraByIdQuery(id));
        if (!orden.Success)
            return BadRequest();
        return Ok(Common.ApiResponse<object>.Ok(orden.Data!.Recepciones));
    }
}
