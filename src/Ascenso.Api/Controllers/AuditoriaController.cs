using Ascenso.Application.Auditoria;
using Ascenso.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ascenso.Api.Controllers;

/// <summary>
/// Consulta estrictamente de solo lectura del historial de auditoría de decisiones (RF-35-HU-2, RF-35-HU-3).
/// No expone endpoints POST, PUT, PATCH ni DELETE.
/// </summary>
[ApiController]
[Route("api/v1/postulaciones")]
public sealed class AuditoriaController : ControllerBase
{
    private readonly IMediator _mediator;

    public AuditoriaController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}/auditoria")]
    [Authorize(Roles = $"{nameof(RolUsuario.CoordinadorDePrograma)},{nameof(RolUsuario.DireccionFundacion)}")]
    [ProducesResponseType(typeof(HistorialAuditoriaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<HistorialAuditoriaDto>> GetHistorial(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetHistorialAuditoriaQuery(id), cancellationToken);
        return Ok(result);
    }
}
