using EnergyPrediction.Application.DTOs;
using EnergyPrediction.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnergyPrediction.API.Controllers;

[ApiController]
[Authorize]
[Route("api/energy-records")]
[Produces("application/json")]
public sealed class EnergyRecordsController(IEnergyConsumptionService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<EnergyRecordDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponse<EnergyRecordDto>>> GetPage(
        [FromQuery] int? buildingId,
        [FromQuery] DateTimeOffset? fromUtc,
        [FromQuery] DateTimeOffset? toUtc,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100,
        CancellationToken cancellationToken = default)
    {
        var response = await service.GetPageAsync(
            buildingId,
            fromUtc,
            toUtc,
            page,
            pageSize,
            cancellationToken);
        return Ok(response);
    }

    [HttpGet("summary")]
    [ProducesResponseType(typeof(EnergyConsumptionSummaryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<EnergyConsumptionSummaryDto>> GetSummary(
        [FromQuery] int? buildingId,
        [FromQuery] DateTimeOffset? fromUtc,
        [FromQuery] DateTimeOffset? toUtc,
        CancellationToken cancellationToken = default)
    {
        var response = await service.GetSummaryAsync(buildingId, fromUtc, toUtc, cancellationToken);
        return Ok(response);
    }

    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(EnergyRecordDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EnergyRecordDto>> GetById(long id, CancellationToken cancellationToken)
    {
        var record = await service.GetByIdAsync(id, cancellationToken);
        return record is null ? NotFound() : Ok(record);
    }

    [HttpPost]
    [ProducesResponseType(typeof(EnergyRecordDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EnergyRecordDto>> Create(
        [FromBody] SaveEnergyRecordRequest request,
        CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:long}")]
    [ProducesResponseType(typeof(EnergyRecordDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EnergyRecordDto>> Update(
        long id,
        [FromBody] SaveEnergyRecordRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await service.UpdateAsync(id, request, cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var deleted = await service.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
