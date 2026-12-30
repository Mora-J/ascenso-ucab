using Ascenso.Application.Catalogos;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ascenso.Api.Controllers;

[ApiController]
[Route("api/v1/catalogos")]
[Authorize]
public sealed class CatalogosController : ControllerBase
{
    private readonly IMediator _mediator;

    public CatalogosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Consulta de solo lectura de los catálogos precargados Nivel A (RF-13, RF-14, RF-38 y RF-37 para Coordinador).
    /// </summary>
    [HttpGet("semilla")]
    [ProducesResponseType(typeof(CatalogosSemillaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CatalogosSemillaDto>> GetSemilla(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCatalogosSemillaQuery(), cancellationToken);
        return Ok(result);
    }
}
