using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaComercial.Application.Common.Interfaces;
using SistemaComercial.Application.Features.Usuarios.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Usuarios.Queries.GetRoles;

public class GetRolesHandler : IRequestHandler<GetRolesQuery, Result<List<RolDto>>>
{
    private readonly IAppDbContext _db;

    public GetRolesHandler(IAppDbContext db) => _db = db;

    public async Task<Result<List<RolDto>>> Handle(GetRolesQuery request, CancellationToken ct)
    {
        var roles = await _db.Roles
            .OrderBy(r => r.Id)
            .Select(r => new RolDto
            {
                Id = r.Id,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion
            })
            .ToListAsync(ct);

        return Result<List<RolDto>>.Ok(roles);
    }
}