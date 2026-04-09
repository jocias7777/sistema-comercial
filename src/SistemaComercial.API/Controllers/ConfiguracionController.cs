using MediatR;
using Microsoft.AspNetCore.Mvc;
using SistemaComercial.API.Common;
using SistemaComercial.Application.Features.Configuracion.Commands.CreateBodega;
using SistemaComercial.Application.Features.Configuracion.Commands.CreateListaPrecio;
using SistemaComercial.Application.Features.Configuracion.Commands.CreateSucursal;
using SistemaComercial.Application.Features.Configuracion.Commands.UpdateEmpresaConfig;
using SistemaComercial.Application.Features.Configuracion.Commands.UpdateSucursal;
using SistemaComercial.Application.Features.Configuracion.Queries.GetBodegas;
using SistemaComercial.Application.Features.Configuracion.Queries.GetEmpresaConfig;
using SistemaComercial.Application.Features.Configuracion.Queries.GetListasPrecios;
using SistemaComercial.Application.Features.Configuracion.Queries.GetSucursales;

namespace SistemaComercial.API.Controllers;

public class ConfiguracionController : BaseController
{
    // ── Empresa ──────────────────────────────────────────
    [HttpGet("empresa")]
    public async Task<IActionResult> GetEmpresa()
        => ToResponse(await Mediator.Send(new GetEmpresaConfigQuery()));

    [HttpPut("empresa")]
    public async Task<IActionResult> UpdateEmpresa([FromBody] UpdateEmpresaConfigCommand command)
        => ToResponse(await Mediator.Send(command));

    // ── Sucursales ────────────────────────────────────────
    [HttpGet("sucursales")]
    public async Task<IActionResult> GetSucursales([FromQuery] bool? soloActivas)
        => ToResponse(await Mediator.Send(new GetSucursalesQuery(soloActivas)));

    [HttpPost("sucursales")]
    public async Task<IActionResult> CreateSucursal([FromBody] CreateSucursalCommand command)
        => ToResponse(await Mediator.Send(command));

    [HttpPut("sucursales/{id}")]
    public async Task<IActionResult> UpdateSucursal(int id, [FromBody] UpdateSucursalCommand command)
        => ToResponse(await Mediator.Send(command with { Id = id }));

    // ── Bodegas ───────────────────────────────────────────
    [HttpGet("bodegas")]
    public async Task<IActionResult> GetBodegas([FromQuery] int? sucursalId)
        => ToResponse(await Mediator.Send(new GetBodegasQuery(sucursalId)));

    [HttpPost("bodegas")]
    public async Task<IActionResult> CreateBodega([FromBody] CreateBodegaCommand command)
        => ToResponse(await Mediator.Send(command));

    // ── Listas de Precio ──────────────────────────────────
    [HttpGet("listas-precio")]
    public async Task<IActionResult> GetListasPrecios()
        => ToResponse(await Mediator.Send(new GetListasPreciosQuery()));

    [HttpPost("listas-precio")]
    public async Task<IActionResult> CreateListaPrecio([FromBody] CreateListaPrecioCommand command)
        => ToResponse(await Mediator.Send(command));
}