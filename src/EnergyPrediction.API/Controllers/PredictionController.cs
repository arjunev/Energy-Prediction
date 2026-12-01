using EnergyPrediction.Application.DTOs;
using EnergyPrediction.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EnergyPrediction.API.Controllers;

[ApiController]
[Authorize]
[Route("api/prediction")]
[Produces("application/json")]
public sealed class PredictionController(
    IEnergyPredictionService predictionService,
    IPredictionHistoryService historyService) : ControllerBase
{
    [HttpPost("predict")]
    [ProducesResponseType(typeof(PredictionResultDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<PredictionResultDto>> Predict(
        [FromBody] PredictEnergyRequest request,
        CancellationToken cancellationToken)
    {
        var result = await predictionService.PredictAsync(request, cancellationToken);
        return Ok(result);
    }

    [HttpPost("train")]
    [ProducesResponseType(typeof(ModelTrainingMetricsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<ModelTrainingMetricsDto>> Train(
        [FromBody] TrainModelRequest request,
        CancellationToken cancellationToken)
    {
        var metrics = await predictionService.TrainAsync(request.BuildingId, cancellationToken);
        return Ok(metrics);
    }

    [HttpGet("metrics")]
    [ProducesResponseType(typeof(ModelTrainingMetricsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ModelTrainingMetricsDto>> GetMetrics(CancellationToken cancellationToken)
    {
        var metrics = await predictionService.GetLatestMetricsAsync(cancellationToken);
        return metrics is null ? NotFound() : Ok(metrics);
    }

    [HttpGet("history")]
    [ProducesResponseType(typeof(PredictionHistoryPagedResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PredictionHistoryPagedResponse>> GetHistory(
        [FromQuery] int? buildingId,
        [FromQuery] DateTimeOffset? fromUtc,
        [FromQuery] DateTimeOffset? toUtc,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 100,
        CancellationToken cancellationToken = default)
    {
        var history = await historyService.GetHistoryAsync(
            buildingId,
            fromUtc,
            toUtc,
            page,
            pageSize,
            cancellationToken);
        return Ok(history);
    }

    [HttpGet("latest")]
    [ProducesResponseType(typeof(PredictionHistoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PredictionHistoryDto>> GetLatest(
        [FromQuery] int? buildingId,
        CancellationToken cancellationToken)
    {
        var latest = await historyService.GetLatestAsync(buildingId, cancellationToken);
        return latest is null ? NotFound() : Ok(latest);
    }

    [HttpPut("{id:long}/actual")]
    [ProducesResponseType(typeof(PredictionHistoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PredictionHistoryDto>> RecordActual(
        long id,
        [FromBody] RecordActualPredictionRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await historyService.RecordActualAsync(
            id,
            request.ActualEnergyConsumptionKwh,
            cancellationToken);
        return updated is null ? NotFound() : Ok(updated);
    }
}
