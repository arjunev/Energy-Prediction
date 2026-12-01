namespace EnergyPrediction.Infrastructure.ML;

public sealed record EnergyModelEvaluationResult(
    string ModelName,
    int TrainingRowCount,
    int TestRowCount,
    DateTime TrainingStartUtc,
    DateTime TrainingEndUtc,
    DateTime TestStartUtc,
    DateTime TestEndUtc,
    double MeanAbsoluteError,
    double RootMeanSquaredError,
    double RSquared,
    double BaselineMeanAbsoluteError,
    double BaselineRootMeanSquaredError);
