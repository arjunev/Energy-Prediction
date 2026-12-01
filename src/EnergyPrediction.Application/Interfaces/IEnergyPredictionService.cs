using EnergyPrediction.Application.DTOs;

namespace EnergyPrediction.Application.Interfaces;

public interface IEnergyPredictionService
{
    Task<PredictionResultDto> PredictAsync(
        PredictEnergyRequest request,
        CancellationToken cancellationToken);

    Task<ModelTrainingMetricsDto> TrainAsync(
        int buildingId,
        CancellationToken cancellationToken);

    Task<ModelTrainingMetricsDto?> GetLatestMetricsAsync(CancellationToken cancellationToken);
}
