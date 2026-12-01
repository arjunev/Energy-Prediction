namespace EnergyPrediction.Infrastructure.ML;

public sealed record EnergyModelTrainingSummary(
    string ModelPath,
    string ModelName,
    int TotalFeatureRows,
    int TrainingRowCount,
    int HoldoutRowCount,
    DateTime TrainingStartUtc,
    DateTime TrainingEndUtc,
    DateTime HoldoutStartUtc,
    DateTime HoldoutEndUtc);
