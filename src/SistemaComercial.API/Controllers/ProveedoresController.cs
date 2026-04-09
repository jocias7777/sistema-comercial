using Microsoft.AspNetCore.Mvc;
using SistemaComercial.Application.Features.Proveedores.Commands.CreateProveedor;
using SistemaComercial.Application.Features.Proveedores.Commands.UpdateProveedor;
using SistemaComercial.Application.Features.Proveedores.Queries.GetProveedores;

namespace SistemaComercial.API.Controllers;

public class ProveedoresController : BaseController
{
    [HttpGet]
    public async Task<IActionResult> GetProveedores(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null)
        => ToResponse(await Mediator.Send(new GetProveedoresQuery(page, pageSize, search)));

    [HttpPost]
    public async Task<IActionResult> CreateProveedor([FromBody] CreateProveedorCommand cmd)
        => ToResponse(await Mediator.Send(cmd));

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProveedor(int id, [FromBody] UpdateProveedorCommand cmd)
        => ToResponse(await Mediator.Send(cmd with { Id = id }));
}
