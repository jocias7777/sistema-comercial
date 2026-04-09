using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace SistemaComercial.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    private IMediator? _mediator;
    protected IMediator Mediator => _mediator ??= HttpContext.RequestServices.GetService(typeof(IMediator)) as IMediator
        ?? throw new InvalidOperationException("IMediator not registered");

    protected IActionResult ToResponse<T>(T result)
    {
        // Puedes personalizar la conversión de Result<T> a IActionResult aquí si lo necesitas
        return Ok(result);
    }
}
