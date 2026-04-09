using Microsoft.AspNetCore.Mvc;
using SistemaComercial.Application.Features.Clientes.Commands.AddDireccion;
using SistemaComercial.Application.Features.Clientes.Commands.BloquearCliente;
using SistemaComercial.Application.Features.Clientes.Commands.CreateCliente;
using SistemaComercial.Application.Features.Clientes.Commands.DesbloquearCliente;
using SistemaComercial.Application.Features.Clientes.Commands.UpdateCliente;
using SistemaComercial.Application.Features.Clientes.Queries.GetClienteById;
using SistemaComercial.Application.Features.Clientes.Queries.GetClientes;
using SistemaComercial.Application.Features.Clientes.Queries.ValidarNit;
using SistemaComercial.Domain.Enums;

namespace SistemaComercial.API.Controllers;

public class ClientesController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetClientes(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] SegmentoCliente? segmento = null,
        [FromQuery] EstadoCliente? estado = null,
        [FromQuery] bool? tieneCredito = null)
        => ToResponse(await Mediator.Send(
            new GetClientesQuery(page, pageSize, search, segmento, estado, tieneCredito)));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCliente(int id)
        => ToResponse(await Mediator.Send(new GetClienteByIdQuery(id)));

    [HttpPost]
    public async Task<IActionResult> CreateCliente([FromBody] CreateClienteCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCliente(int id, [FromBody] UpdateClienteCommand cmd)
        => ToResponse(await Mediator.Send(cmd with { Id = id }));

    [HttpPost("{id}/bloquear")]
    public async Task<IActionResult> Bloquear(int id, [FromBody] BloquearClienteCommand cmd)
        => ToResponse(await Mediator.Send(cmd with { Id = id }));

    [HttpPost("{id}/desbloquear")]
    public async Task<IActionResult> Desbloquear(int id)
        => ToResponse(await Mediator.Send(new DesbloquearClienteCommand(id)));

    [HttpPost("{id}/direcciones")]
    public async Task<IActionResult> AddDireccion(int id, [FromBody] AddDireccionCommand cmd)
        => ToResponse(await Mediator.Send(cmd with { ClienteId = id }));

    [HttpGet("validar-nit")]
    public async Task<IActionResult> ValidarNit([FromQuery] string nit)
        => ToResponse(await Mediator.Send(new ValidarNitQuery(nit)));
}
