using EnergyPrediction.Domain.Entities;
using Microsoft.ML;

namespace EnergyPrediction.Infrastructure.ML;

/// <summary>Evaluates a previously fitted artifact on the final chronological holdout only.</summary>
public sealed class EnergyModelEvaluator
{
    private const float TrainingFraction = 0.8f;
    private readonly MLContext _mlContext = new();
    private readonly EnergyTrainingDataBuilder _dataBuilder = new();

    public EnergyModelEvaluationResult Evaluate(
        IEnumerable<EnergyConsumptionRecord> sourceRecords,
        string modelPath,
        string modelName = FastTreeEnergyModelTrainer.ModelName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelPath);
        ArgumentException.ThrowIfNullOrWhiteSpace(modelName);

        var examples = _dataBuilder.Build(sourceRecords)
            .OrderBy(example => example.TargetTimestampUtc)
            .ThenBy(example => example.BuildingId)
            .ToArray();

        if (examples.Length < 10)
        {
            throw new InvalidOperationException(
                $"At least 10 complete chronological examples are required for evaluation; found {examples.Length}.");
        }

        var trainingRowCount = (int)Math.Floor(examples.Length * TrainingFraction);
        var holdoutExamples = examples[trainingRowCount..];
        if (trainingRowCount < 2 || holdoutExamples.Length < 2)
        {
            throw new InvalidOperationException("The chronological split did not produce enough training and holdout rows.");
        }

        var fullModelPath = Path.GetFullPath(modelPath);
        if (!File.Exists(fullModelPath))
        {
            throw new FileNotFoundException("The trained ML.NET model artifact was not found.", fullModelPath);
        }

        var model = _mlContext.Model.Load(fullModelPath, out _);
        var holdoutData = _mlContext.Data.LoadFromEnumerable(
            holdoutExamples.Select(example => example.ToModelInput()));
        var scoredHoldout = model.Transform(holdoutData);
        var metrics = _mlContext.Regression.Evaluate(
            scoredHoldout,
            labelColumnName: "Label",
            scoreColumnName: "Score");

        var trainingExamples = examples[..trainingRowCount];
        var meanTarget = trainingExamples.Average(example => (double)example.LabelEnergyConsumptionKwh);
        var baselineErrors = holdoutExamples
            .Select(example => meanTarget - example.LabelEnergyConsumptionKwh)
            .ToArray();
        var baselineMae = baselineErrors.Average(Math.Abs);
        var baselineRmse = Math.Sqrt(baselineErrors.Average(error => error * error));

        return new EnergyModelEvaluationResult(
            modelName,
            trainingRowCount,
            holdoutExamples.Length,
            examples[0].TargetTimestampUtc,
            examples[trainingRowCount - 1].TargetTimestampUtc,
            holdoutExamples[0].TargetTimestampUtc,
            holdoutExamples[^1].TargetTimestampUtc,
            metrics.MeanAbsoluteError,
            metrics.RootMeanSquaredError,
            metrics.RSquared,
            baselineMae,
            baselineRmse);
    }
}
