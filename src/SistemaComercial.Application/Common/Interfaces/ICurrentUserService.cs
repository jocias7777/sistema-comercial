namespace SistemaComercial.Application.Common.Interfaces;

public interface ICurrentUserService
{
    int UserId { get; }
    string Username { get; }
    string Rol { get; }
    int? SucursalId { get; }
    bool IsAuthenticated { get; }
}