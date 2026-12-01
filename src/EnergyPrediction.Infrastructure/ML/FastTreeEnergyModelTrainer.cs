using EnergyPrediction.Domain.Entities;
using Microsoft.ML;
using Microsoft.ML.Trainers.FastTree;

namespace EnergyPrediction.Infrastructure.ML;

/// <summary>Trains FastTree on the chronological training segment and saves a reusable ML.NET model.</summary>
public sealed class FastTreeEnergyModelTrainer
{
    public const string ModelName = "FastTree Regression";
    private const float TrainingFraction = 0.8f;

    private readonly MLContext _mlContext;
    private readonly EnergyTrainingDataBuilder _dataBuilder;

    public FastTreeEnergyModelTrainer(int seed = 20261127)
    {
        _mlContext = new MLContext(seed);
        _dataBuilder = new EnergyTrainingDataBuilder();
    }

    public EnergyModelTrainingSummary TrainAndSave(
        IEnumerable<EnergyConsumptionRecord> sourceRecords,
        string modelPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelPath);

        var examples = _dataBuilder.Build(sourceRecords);
        if (examples.Count < 10)
        {
            throw new InvalidOperationException(
                $"At least 10 complete chronological training examples are required; found {examples.Count}.");
        }

        var orderedExamples = examples
            .OrderBy(example => example.TargetTimestampUtc)
            .ThenBy(example => example.BuildingId)
            .ToArray();
        var trainingRowCount = (int)Math.Floor(orderedExamples.Length * TrainingFraction);
        if (trainingRowCount < 2 || trainingRowCount >= orderedExamples.Length)
        {
            throw new InvalidOperationException("The chronological split did not produce both training and holdout rows.");
        }

        var trainingRows = orderedExamples[..trainingRowCount]
            .Select(example => example.ToModelInput())
            .ToArray();
        var trainingData = _mlContext.Data.LoadFromEnumerable(trainingRows);

        var pipeline = _mlContext.Regression.Trainers.FastTree(
            new FastTreeRegressionTrainer.Options
            {
                LabelColumnName = "Label",
                FeatureColumnName = "Features",
                NumberOfLeaves = 20,
                NumberOfTrees = 200,
                MinimumExampleCountPerLeaf = 10
            });

        var model = pipeline.Fit(trainingData);
        var fullModelPath = Path.GetFullPath(modelPath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullModelPath)!);
        _mlContext.Model.Save(model, trainingData.Schema, fullModelPath);

        var firstTraining = orderedExamples[0];
        var lastTraining = orderedExamples[trainingRowCount - 1];
        var firstHoldout = orderedExamples[trainingRowCount];
        var lastHoldout = orderedExamples[^1];

        return new EnergyModelTrainingSummary(
            fullModelPath,
            ModelName,
            orderedExamples.Length,
            trainingRowCount,
            orderedExamples.Length - trainingRowCount,
            firstTraining.TargetTimestampUtc,
            lastTraining.TargetTimestampUtc,
            firstHoldout.TargetTimestampUtc,
            lastHoldout.TargetTimestampUtc);
    }

    public float LoadAndPredict(string modelPath, EnergyModelInput input)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelPath);
        ArgumentNullException.ThrowIfNull(input);

        var fullModelPath = Path.GetFullPath(modelPath);
        if (!File.Exists(fullModelPath))
        {
            throw new FileNotFoundException("The trained ML.NET model artifact was not found.", fullModelPath);
        }

        var model = _mlContext.Model.Load(fullModelPath, out _);
        var predictionEngine = _mlContext.Model.CreatePredictionEngine<EnergyModelInput, EnergyModelOutput>(model);
        return predictionEngine.Predict(input).PredictedEnergyConsumptionKwh;
    }
}
