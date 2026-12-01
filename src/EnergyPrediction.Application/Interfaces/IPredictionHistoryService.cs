using EnergyPrediction.Application.DTOs;

namespace EnergyPrediction.Application.Interfaces;

public interface IPredictionHistoryService
{
    Task<PredictionHistoryPagedResponse> GetHistoryAsync(
        int? buildingId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<PredictionHistoryDto?> GetLatestAsync(
        int? buildingId,
        CancellationToken cancellationToken);

    Task<PredictionHistoryDto?> RecordActualAsync(
        long id,
        decimal actualEnergyConsumptionKwh,
        CancellationToken cancellationToken);
}
