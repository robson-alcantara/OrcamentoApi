using Microsoft.AspNetCore.Mvc;
using OrcamentoApi.Application.Dtos;
using OrcamentoApi.Application.Services;
using OrcamentoApi.Application.Validation;

namespace OrcamentoApi.Controllers;

[ApiController]
[Route("budgets")]
public sealed class BudgetsController(IBudgetService service) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(BudgetResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BudgetResponse>> Post(
        [FromBody] BudgetRequest request,
        CancellationToken cancellationToken)
    {
        var errors = BudgetRequestValidator.Validate(request);
        if (errors.Count > 0)
        {
            return BadRequest(new ValidationProblemDetails(errors));
        }

        var response = await service.CreateAsync(request, cancellationToken);
        return Created($"/budgets/{response.Id}", response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<BudgetResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<BudgetResponse>>> Get(CancellationToken cancellationToken)
    {
        var budgets = await service.ListAsync(cancellationToken);
        return Ok(budgets);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(BudgetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BudgetResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var budget = await service.GetByIdAsync(id, cancellationToken);
        if (budget is null) return NotFound();
        return Ok(budget);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(BudgetResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BudgetResponse>> Put(
        Guid id,
        [FromBody] BudgetRequest request,
        CancellationToken cancellationToken)
    {
        var errors = BudgetRequestValidator.ValidateUpdate(request);
        if (errors.Count > 0)
        {
            return BadRequest(new ValidationProblemDetails(errors));
        }

        var response = await service.UpdateAsync(id, request, cancellationToken);
        if (response is null) return NotFound();

        return Ok(response);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var removed = await service.RemoveAsync(id, cancellationToken);
        if (!removed) return NotFound();

        return NoContent();
    }
}
