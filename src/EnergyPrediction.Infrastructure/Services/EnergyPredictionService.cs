using EnergyPrediction.Application.DTOs;
using EnergyPrediction.Application.Interfaces;
using EnergyPrediction.Application.Services.Exceptions;
using EnergyPrediction.Domain.Entities;
using EnergyPrediction.Infrastructure.Data;
using EnergyPrediction.Infrastructure.ML;
using Microsoft.EntityFrameworkCore;

namespace EnergyPrediction.Infrastructure.Services;

public sealed class EnergyPredictionService(
    EnergyPredictionDbContext dbContext,
    FastTreeEnergyModelTrainer trainer,
    EnergyModelEvaluator evaluator,
    FastTreeModelProvider modelProvider,
    string modelPath,
    IEnergyPredictionRepository predictionRepository) : IEnergyPredictionService
{
    public async Task<PredictionResultDto> PredictAsync(
        PredictEnergyRequest request,
        CancellationToken cancellationToken)
    {
        ValidatePredictionRequest(request);
        if (!await dbContext.Buildings.AnyAsync(building => building.Id == request.BuildingId, cancellationToken))
        {
            throw new BuildingNotFoundException(request.BuildingId);
        }

        var timestampUtc = request.PredictionTimestamp.UtcDateTime;
        var hourOfDay = timestampUtc.Hour;
        var dayOfWeek = (int)timestampUtc.DayOfWeek;
        var isWeekend = timestampUtc.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        var input = new EnergyModelInput
        {
            Features =
            [
                (float)request.Temperature,
                (float)request.Humidity,
                request.Occupancy,
                hourOfDay,
                dayOfWeek,
                isWeekend ? 1f : 0f
            ]
        };

        var prediction = Math.Max(0f, modelProvider.Predict(input));
        var predictionTimestamp = new DateTimeOffset(timestampUtc, TimeSpan.Zero);
        var parameters = new PredictionInputDto(
            request.BuildingId,
            predictionTimestamp,
            request.Temperature,
            request.Humidity,
            request.Occupancy,
            hourOfDay,
            dayOfWeek,
            isWeekend);

        var predictedValue = decimal.Round((decimal)prediction, 3);
        await predictionRepository.AddAsync(new PredictionRecord
        {
            BuildingId = request.BuildingId,
            PredictionTimestamp = timestampUtc,
            Temperature = request.Temperature,
            Humidity = request.Humidity,
            Occupancy = request.Occupancy,
            HourOfDay = hourOfDay,
            DayOfWeek = dayOfWeek,
            IsWeekend = isWeekend,
            PredictedEnergyConsumptionKwh = predictedValue,
            ModelName = FastTreeEnergyModelTrainer.ModelName,
            CreatedAtUtc = DateTime.UtcNow
        }, cancellationToken);
        await predictionRepository.SaveChangesAsync(cancellationToken);

        return new PredictionResultDto(
            predictedValue,
            predictionTimestamp,
            parameters,
            FastTreeEnergyModelTrainer.ModelName);
    }

    public async Task<ModelTrainingMetricsDto> TrainAsync(
        int buildingId,
        CancellationToken cancellationToken)
    {
        if (buildingId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(buildingId), "Building ID must be positive.");
        }

        var buildingExists = await dbContext.Buildings.AnyAsync(
            building => building.Id == buildingId,
            cancellationToken);
        if (!buildingExists)
        {
            throw new BuildingNotFoundException(buildingId);
        }

        var records = await dbContext.EnergyConsumptionRecords
            .AsNoTracking()
            .Where(record => record.BuildingId == buildingId)
            .OrderBy(record => record.Timestamp)
            .ToListAsync(cancellationToken);

        if (records.Count == 0)
        {
            throw new InsufficientTrainingDataException($"No energy readings are available for building {buildingId}.");
        }

        EnergyModelTrainingSummary training;
        EnergyModelEvaluationResult evaluation;
        try
        {
            training = trainer.TrainAndSave(records, modelPath);
            evaluation = evaluator.Evaluate(records, modelPath);
        }
        catch (InvalidOperationException exception)
        {
            throw new InsufficientTrainingDataException(exception.Message);
        }

        modelProvider.ReloadIfAvailable();

        var metrics = new ModelTrainingMetrics
        {
            ModelName = evaluation.ModelName,
            TrainedAtUtc = DateTime.UtcNow,
            TrainingStartUtc = training.TrainingStartUtc,
            TrainingEndUtc = training.TrainingEndUtc,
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

        dbContext.ModelTrainingMetrics.Add(metrics);
        await dbContext.SaveChangesAsync(cancellationToken);

        return ToDto(metrics);
    }

    public async Task<ModelTrainingMetricsDto?> GetLatestMetricsAsync(CancellationToken cancellationToken)
    {
        var metrics = await dbContext.ModelTrainingMetrics
            .AsNoTracking()
            .OrderByDescending(item => item.TrainedAtUtc)
            .ThenByDescending(item => item.Id)
            .FirstOrDefaultAsync(cancellationToken);

        return metrics is null ? null : ToDto(metrics);
    }

    private static void ValidatePredictionRequest(PredictEnergyRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.BuildingId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.BuildingId), "Building ID must be positive.");
        }

        if (request.PredictionTimestamp == default)
        {
            throw new ArgumentException("Prediction timestamp is required.", nameof(request.PredictionTimestamp));
        }

        var timestampUtc = request.PredictionTimestamp.UtcDateTime;
        if (timestampUtc.Minute != 0 || timestampUtc.Second != 0 || timestampUtc.Millisecond != 0)
        {
            throw new ArgumentException("Prediction timestamp must be aligned to the start of an hour.", nameof(request.PredictionTimestamp));
        }

        var currentHourUtc = DateTime.UtcNow;
        currentHourUtc = new DateTime(
            currentHourUtc.Year,
            currentHourUtc.Month,
            currentHourUtc.Day,
            currentHourUtc.Hour,
            0,
            0,
            DateTimeKind.Utc);
        if (timestampUtc <= currentHourUtc)
        {
            throw new ArgumentException("Prediction timestamp must be in a future hour.", nameof(request.PredictionTimestamp));
        }

        if (request.Temperature is < -80m or > 80m)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Temperature), "Temperature must be between -80 and 80 °C.");
        }

        if (request.Humidity is < 0m or > 100m)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Humidity), "Humidity must be between 0 and 100 percent.");
        }

        if (request.Occupancy is < 0 or > 100000)
        {
            throw new ArgumentOutOfRangeException(nameof(request.Occupancy), "Occupancy must be between 0 and 100,000.");
        }
    }

    private static ModelTrainingMetricsDto ToDto(ModelTrainingMetrics metrics) => new(
        metrics.Id,
        metrics.ModelName,
        new DateTimeOffset(DateTime.SpecifyKind(metrics.TrainedAtUtc, DateTimeKind.Utc)),
        new DateTimeOffset(DateTime.SpecifyKind(metrics.TrainingStartUtc, DateTimeKind.Utc)),
        new DateTimeOffset(DateTime.SpecifyKind(metrics.TrainingEndUtc, DateTimeKind.Utc)),
        new DateTimeOffset(DateTime.SpecifyKind(metrics.TestStartUtc, DateTimeKind.Utc)),
        new DateTimeOffset(DateTime.SpecifyKind(metrics.TestEndUtc, DateTimeKind.Utc)),
        metrics.TrainingRowCount,
        metrics.TestRowCount,
        metrics.MeanAbsoluteError,
        metrics.RootMeanSquaredError,
        metrics.RSquared,
        metrics.BaselineMeanAbsoluteError,
        metrics.BaselineRootMeanSquaredError);
}
