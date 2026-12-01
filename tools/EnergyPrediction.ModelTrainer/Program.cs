using System.Text.Json;
using EnergyPrediction.Domain.Entities;
using EnergyPrediction.Infrastructure.Data;
using EnergyPrediction.Infrastructure.ML;
using Microsoft.EntityFrameworkCore;

var buildingId = ReadIntOption(args, "--building-id", 1);
var modelPath = ReadStringOption(args, "--model") ?? "artifacts/energy-consumption-model.zip";
var connectionString = GetConnectionString();
var options = new DbContextOptionsBuilder<EnergyPredictionDbContext>()
    .UseSqlServer(connectionString, sqlServer => sqlServer.EnableRetryOnFailure())
    .Options;

await using var dbContext = new EnergyPredictionDbContext(options);
var records = await dbContext.EnergyConsumptionRecords
    .AsNoTracking()
    .Where(record => record.BuildingId == buildingId)
    .OrderBy(record => record.Timestamp)
    .ToListAsync();

if (records.Count == 0)
{
    throw new InvalidOperationException($"No energy readings found for building {buildingId}.");
}

var trainer = new FastTreeEnergyModelTrainer();
var summary = trainer.TrainAndSave(records, modelPath);
var latestExample = new EnergyTrainingDataBuilder()
    .Build(records)
    .OrderBy(example => example.TargetTimestampUtc)
    .Last();
var smokeTestPrediction = trainer.LoadAndPredict(modelPath, latestExample.ToModelInput());
var evaluation = new EnergyModelEvaluator().Evaluate(records, modelPath);
var persistedMetrics = new ModelTrainingMetrics
{
    ModelName = evaluation.ModelName,
    TrainedAtUtc = DateTime.UtcNow,
    TrainingStartUtc = evaluation.TrainingStartUtc,
    TrainingEndUtc = evaluation.TrainingEndUtc,
    TestStartUtc = evaluation.TestStartUtc,
    TestEndUtc = evaluation.TestEndUtc,
    TrainingRowCount = evaluation.TrainingRowCount,
    TestRowCount = evaluation.TestRowCount,
    MeanAbsoluteError = (decimal)evaluation.MeanAbsoluteError,
    RootMeanSquaredError = (decimal)evaluation.RootMeanSquaredError,
    RSquared = (decimal)evaluation.RSquared,
    BaselineMeanAbsoluteError = (decimal)evaluation.BaselineMeanAbsoluteError,
    BaselineRootMeanSquaredError = (decimal)evaluation.BaselineRootMeanSquaredError
};
dbContext.ModelTrainingMetrics.Add(persistedMetrics);
await dbContext.SaveChangesAsync();

Console.WriteLine($"Model: {summary.ModelName}");
Console.WriteLine($"Artifact: {summary.ModelPath}");
Console.WriteLine($"Feature rows: {summary.TotalFeatureRows:N0}");
Console.WriteLine($"Chronological training rows: {summary.TrainingRowCount:N0} ({summary.TrainingStartUtc:O} to {summary.TrainingEndUtc:O})");
Console.WriteLine($"Reserved holdout rows: {summary.HoldoutRowCount:N0} ({summary.HoldoutStartUtc:O} to {summary.HoldoutEndUtc:O})");
Console.WriteLine($"Saved model load/predict smoke test: {smokeTestPrediction:F3} kWh for {latestExample.TargetTimestampUtc:O}.");
Console.WriteLine("Chronological holdout evaluation (actual ML.NET results):");
Console.WriteLine($"  MAE: {evaluation.MeanAbsoluteError:F4} kWh");
Console.WriteLine($"  RMSE: {evaluation.RootMeanSquaredError:F4} kWh");
Console.WriteLine($"  R-squared: {evaluation.RSquared:F6}");
Console.WriteLine("Training-mean baseline on the same holdout:");
Console.WriteLine($"  MAE: {evaluation.BaselineMeanAbsoluteError:F4} kWh");
Console.WriteLine($"  RMSE: {evaluation.BaselineRootMeanSquaredError:F4} kWh");
Console.WriteLine($"Persisted metrics row ID: {persistedMetrics.Id}");
Console.WriteLine($"Evaluation window: {evaluation.TestStartUtc:O} to {evaluation.TestEndUtc:O} ({evaluation.TestRowCount:N0} rows).");

static string? ReadStringOption(string[] args, string name)
{
    var index = Array.FindIndex(args, argument => string.Equals(argument, name, StringComparison.OrdinalIgnoreCase));
    if (index < 0)
    {
        return null;
    }

    if (index + 1 >= args.Length || args[index + 1].StartsWith("--", StringComparison.Ordinal))
    {
        throw new ArgumentException($"Option {name} requires a value.");
    }

    return args[index + 1];
}

static int ReadIntOption(string[] args, string name, int defaultValue)
{
    var value = ReadStringOption(args, name);
    if (value is null)
    {
        return defaultValue;
    }

    if (!int.TryParse(value, out var parsed) || parsed <= 0)
    {
        throw new ArgumentException($"Option {name} must be a positive integer.");
    }

    return parsed;
}

static string GetConnectionString()
{
    var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
    if (!string.IsNullOrWhiteSpace(connectionString))
    {
        return connectionString;
    }

    var appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    using var document = JsonDocument.Parse(File.ReadAllText(appSettingsPath));
    if (document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings)
        && connectionStrings.TryGetProperty("DefaultConnection", out var value)
        && !string.IsNullOrWhiteSpace(value.GetString()))
    {
        return value.GetString()!;
    }

    throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing from appsettings.json and the environment.");
}
