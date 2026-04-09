using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaComercial.API.Common;
using SistemaComercial.Application.Features.Usuarios.Commands.Login;
using SistemaComercial.Application.Features.Usuarios.Commands.VerificarPin;

namespace SistemaComercial.API.Controllers;

public class AuthController : BaseController
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginCommand command)
        => ToResponse(await Mediator.Send(command));

    [HttpPost("verificar-pin")]
    public async Task<IActionResult> VerificarPin([FromBody] VerificarPinCommand command)
        => ToResponse(await Mediator.Send(command));

    [HttpPost("logout")]
    public IActionResult Logout() => Ok(ApiResponse<object>.Ok(null!, "Sesión cerrada."));



#if DEBUG
    [AllowAnonymous]
    [HttpGet("hash-password")]
    public IActionResult HashPassword([FromQuery] string password)
        => Ok(new { hash = BCrypt.Net.BCrypt.HashPassword(password) });
#endif

}