namespace EnergyPrediction.Application.DTOs;

public sealed record ModelTrainingMetricsDto(
    long Id,
    string ModelName,
    DateTimeOffset TrainedAtUtc,
    DateTimeOffset TrainingStartUtc,
    DateTimeOffset TrainingEndUtc,
    DateTimeOffset TestStartUtc,
    DateTimeOffset TestEndUtc,
    int TrainingRowCount,
    int TestRowCount,
    decimal MeanAbsoluteError,
    decimal RootMeanSquaredError,
    decimal RSquared,
    decimal? BaselineMeanAbsoluteError,
    decimal? BaselineRootMeanSquaredError);
