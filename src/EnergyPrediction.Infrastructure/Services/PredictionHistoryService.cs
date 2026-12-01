using EnergyPrediction.Application.DTOs;
using EnergyPrediction.Application.Interfaces;
using EnergyPrediction.Application.Services.Exceptions;
using EnergyPrediction.Domain.Entities;

namespace EnergyPrediction.Infrastructure.Services;

public sealed class PredictionHistoryService(
    IEnergyPredictionRepository repository,
    IEnergyConsumptionRepository energyRepository) : IPredictionHistoryService
{
    private const int MaximumPageSize = 500;

    public async Task<PredictionHistoryPagedResponse> GetHistoryAsync(
        int? buildingId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        ValidateBuildingAndRange(buildingId, fromUtc, toUtc);
        if (buildingId is not null
            && !await energyRepository.BuildingExistsAsync(buildingId.Value, cancellationToken))
        {
            throw new BuildingNotFoundException(buildingId.Value);
        }

        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Page must be greater than zero.");
        }

        if (pageSize < 1 || pageSize > MaximumPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), $"Page size must be between 1 and {MaximumPageSize}.");
        }

        var totalCount = await repository.CountHistoryAsync(
            buildingId,
            fromUtc?.UtcDateTime,
            toUtc?.UtcDateTime,
            cancellationToken);
        var records = await repository.GetHistoryPageAsync(
            buildingId,
            fromUtc?.UtcDateTime,
            toUtc?.UtcDateTime,
            checked((page - 1) * pageSize),
            pageSize,
            cancellationToken);

        return new PredictionHistoryPagedResponse(
            records.Select(ToDto).ToArray(),
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize));
    }

    public async Task<PredictionHistoryDto?> GetLatestAsync(
        int? buildingId,
        CancellationToken cancellationToken)
    {
        if (buildingId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(buildingId), "Building ID must be positive.");
        }

        if (buildingId is not null
            && !await energyRepository.BuildingExistsAsync(buildingId.Value, cancellationToken))
        {
            throw new BuildingNotFoundException(buildingId.Value);
        }

        var record = await repository.GetLatestAsync(buildingId, cancellationToken);
        return record is null ? null : ToDto(record);
    }

    public async Task<PredictionHistoryDto?> RecordActualAsync(
        long id,
        decimal actualEnergyConsumptionKwh,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Prediction ID must be positive.");
        }

        if (actualEnergyConsumptionKwh is < 0m or > 100000m)
        {
            throw new ArgumentOutOfRangeException(nameof(actualEnergyConsumptionKwh), "Actual consumption must be between 0 and 100,000 kWh.");
        }

        var record = await repository.GetByIdAsync(id, cancellationToken);
        if (record is null)
        {
            return null;
        }

        record.ActualEnergyConsumptionKwh = actualEnergyConsumptionKwh;
        await repository.SaveChangesAsync(cancellationToken);
        return ToDto(record);
    }

    private static void ValidateBuildingAndRange(
        int? buildingId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc)
    {
        if (buildingId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(buildingId), "Building ID must be positive.");
        }

        if (fromUtc is not null && toUtc is not null && fromUtc > toUtc)
        {
            throw new ArgumentException("fromUtc must be earlier than or equal to toUtc.");
        }
    }

    private static PredictionHistoryDto ToDto(PredictionRecord record) => new(
        record.Id,
        record.BuildingId,
        new DateTimeOffset(DateTime.SpecifyKind(record.PredictionTimestamp, DateTimeKind.Utc)),
        record.Temperature,
        record.Humidity,
        record.Occupancy,
        record.HourOfDay,
        record.DayOfWeek,
        record.IsWeekend,
        record.PredictedEnergyConsumptionKwh,
        record.ActualEnergyConsumptionKwh,
        record.ModelName,
        new DateTimeOffset(DateTime.SpecifyKind(record.CreatedAtUtc, DateTimeKind.Utc)));
}
