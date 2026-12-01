namespace EnergyPrediction.Domain.Entities;

/// <summary>Evaluation values computed from a chronological holdout set.</summary>
public sealed class ModelTrainingMetrics
{
    public long Id { get; set; }

    public string ModelName { get; set; } = string.Empty;

    public DateTime TrainedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime TrainingStartUtc { get; set; }

    public DateTime TrainingEndUtc { get; set; }

    public DateTime TestStartUtc { get; set; }

    public DateTime TestEndUtc { get; set; }

    public int TrainingRowCount { get; set; }

    public int TestRowCount { get; set; }

    public decimal MeanAbsoluteError { get; set; }

    public decimal RootMeanSquaredError { get; set; }

    public decimal RSquared { get; set; }

    public decimal? BaselineMeanAbsoluteError { get; set; }

    public decimal? BaselineRootMeanSquaredError { get; set; }
}
