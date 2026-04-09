namespace SistemaComercial.Application.Features.Usuarios.DTOs;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime TokenExpiry { get; set; }
    public UsuarioDto Usuario { get; set; } = null!;
}

public class VerificarPinResponseDto
{
    public bool Autorizado { get; set; }
    public string? AutorizadoPor { get; set; }
    public string? Mensaje { get; set; }
}