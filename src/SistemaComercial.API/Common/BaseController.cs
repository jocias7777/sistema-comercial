using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.API.Common;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public abstract class BaseController : ControllerBase
{
    private ISender? _mediator;
    protected ISender Mediator =>
        _mediator ??= HttpContext.RequestServices.GetRequiredService<ISender>();

    protected IActionResult ToResponse<T>(Result<T> result)
    {
        if (result.Success)
            return Ok(ApiResponse<T>.Ok(result.Data!));

        return BadRequest(ApiResponse<T>.Fail(
            result.Errors.Any() ? result.Errors : new List<string> { result.Error ?? "Error desconocido" }
        ));
    }

    protected IActionResult ToResponse(Result result)
    {
        if (result.Success)
            return Ok(ApiResponse<object>.Ok(null!, "Operación exitosa"));

        return BadRequest(ApiResponse<object>.Fail(
            result.Errors.Any() ? result.Errors : new List<string> { result.Error ?? "Error desconocido" }
        ));
    }
}