using MediatR;
using SistemaComercial.Application.Features.Configuracion.DTOs;
using SistemaComercial.Shared.Common;

namespace SistemaComercial.Application.Features.Configuracion.Queries.GetEmpresaConfig;

public record GetEmpresaConfigQuery : IRequest<Result<EmpresaConfigDto>>;