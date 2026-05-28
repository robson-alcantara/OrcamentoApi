using Microsoft.AspNetCore.Mvc;
using OrcamentoApi.Application.Dtos;
using OrcamentoApi.Application.Services;
using OrcamentoApi.Application.Validation;

namespace OrcamentoApi.Controllers;

[ApiController]
[Route("orcamentos")]
public sealed class OrcamentosController(IOrcamentoService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(OrcamentoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrcamentoResponse>> Post(
        [FromBody] OrcamentoRequest request,
        CancellationToken cancellationToken)
    {
        var errors = OrcamentoRequestValidator.Validar(request);
        if (errors.Count > 0)
        {
            return BadRequest(new ValidationProblemDetails(errors));
        }

        var response = await service.CriarAsync(request, cancellationToken);
        return Created($"/orcamentos/{response.Id}", response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<OrcamentoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<OrcamentoResponse>>> Get(CancellationToken cancellationToken)
    {
        var lista = await service.ListarAsync(cancellationToken);
        return Ok(lista);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(OrcamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrcamentoResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var orc = await service.ObterPorIdAsync(id, cancellationToken);
        if (orc is null) return NotFound();
        return Ok(orc);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(OrcamentoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OrcamentoResponse>> Put(
        Guid id,
        [FromBody] OrcamentoRequest request,
        CancellationToken cancellationToken)
    {
        var errors = OrcamentoRequestValidator.ValidarAtualizacao(request);
        if (errors.Count > 0)
        {
            return BadRequest(new ValidationProblemDetails(errors));
        }

        var response = await service.AtualizarAsync(id, request, cancellationToken);
        if (response is null) return NotFound();

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var removido = await service.RemoverAsync(id, cancellationToken);
        if (!removido) return NotFound();

        return NoContent();
    }
}
