using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Queries.GetUsuarios;

public class GetUsuariosHandler : IRequestHandler<GetUsuariosQuery, Result<PagedResult<UsuarioDto>>>
{
    private readonly IAppDbContext _db;

    public GetUsuariosHandler(IAppDbContext db) => _db = db;

    public async Task<Result<PagedResult<UsuarioDto>>> Handle(GetUsuariosQuery request, CancellationToken ct)
    {
        var query = _db.Usuarios
            .Include(u => u.Rol)
            .Include(u => u.Sucursal)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Busqueda))
        {
            var b = request.Busqueda.ToLower();
            query = query.Where(u =>
                u.Nombre.ToLower().Contains(b) ||
                u.Apellido.ToLower().Contains(b) ||
                u.Email.ToLower().Contains(b) ||
                u.Username.ToLower().Contains(b));
        }

        if (request.RolId.HasValue)
            query = query.Where(u => u.RolId == request.RolId.Value);

        if (request.SucursalId.HasValue)
            query = query.Where(u => u.SucursalId == request.SucursalId.Value);

        if (request.Activo.HasValue)
            query = query.Where(u => u.Activo == request.Activo.Value);

        var total = await query.CountAsync(ct);

        var items = await query
            .OrderBy(u => u.Nombre)
            .ThenBy(u => u.Apellido)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UsuarioDto
            {
                Id = u.Id,
                Nombre = u.Nombre,
                Apellido = u.Apellido,
                Email = u.Email,
                Username = u.Username,
                RolId = u.RolId,
                RolNombre = u.Rol.Nombre,
                SucursalId = u.SucursalId,
                SucursalNombre = u.Sucursal != null ? u.Sucursal.Nombre : null,
                Activo = u.Activo,
                UltimoAcceso = u.UltimoAcceso,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync(ct);

        return Result<PagedResult<UsuarioDto>>.Ok(new PagedResult<UsuarioDto>
        {
            Items = items,
            TotalCount = total,
            Page = request.Page,
            PageSize = request.PageSize
        });
    }
}