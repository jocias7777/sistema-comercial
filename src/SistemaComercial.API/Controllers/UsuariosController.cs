using MediatR;
using Microsoft.AspNetCore.Mvc;
using SistemaComercial.API.Common;
using SistemaComercial.Application.Features.Usuarios.Commands.CreateUsuario;
using SistemaComercial.Application.Features.Usuarios.Commands.ToggleUsuarioActivo;
using SistemaComercial.Application.Features.Usuarios.Commands.UpdateUsuario;
using SistemaComercial.Application.Features.Usuarios.Queries.GetRoles;
using SistemaComercial.Application.Features.Usuarios.Queries.GetUsuarios;

namespace SistemaComercial.API.Controllers;

public class UsuariosController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetUsuarios(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? busqueda = null,
        [FromQuery] int? rolId = null,
        [FromQuery] int? sucursalId = null,
        [FromQuery] bool? activo = null)
        => ToResponse(await Mediator.Send(
            new GetUsuariosQuery(page, pageSize, busqueda, rolId, sucursalId, activo)));

    [HttpPost]
    public async Task<IActionResult> CreateUsuario([FromBody] CreateUsuarioCommand command)
        => ToResponse(await Mediator.Send(command));

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateUsuario(int id, [FromBody] UpdateUsuarioCommand command)
        => ToResponse(await Mediator.Send(command with { Id = id }));

    [HttpPost("{id}/toggle-activo")]
    public async Task<IActionResult> ToggleActivo(int id)
        => ToResponse(await Mediator.Send(new ToggleUsuarioActivoCommand(id)));

    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
        => ToResponse(await Mediator.Send(new GetRolesQuery()));
}