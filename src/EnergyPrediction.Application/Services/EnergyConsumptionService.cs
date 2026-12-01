using EnergyPrediction.Application.DTOs;
using EnergyPrediction.Application.Interfaces;
using EnergyPrediction.Application.Services.Exceptions;
using EnergyPrediction.Domain.Entities;

namespace EnergyPrediction.Application.Services;

public sealed class EnergyConsumptionService(IEnergyConsumptionRepository repository)
    : IEnergyConsumptionService
{
    private const int DefaultPageSize = 100;
    private const int MaximumPageSize = 500;

    public async Task<PagedResponse<EnergyRecordDto>> GetPageAsync(
        int? buildingId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken)
    {
        ValidateFilter(buildingId, fromUtc, toUtc);
        if (page < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(page), "Page must be greater than zero.");
        }

        if (pageSize < 1 || pageSize > MaximumPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(pageSize), $"Page size must be between 1 and {MaximumPageSize}.");
        }

        await EnsureBuildingExistsAsync(buildingId, cancellationToken);
        var from = fromUtc?.UtcDateTime;
        var to = toUtc?.UtcDateTime;
        var totalCount = await repository.CountAsync(buildingId, from, to, cancellationToken);
        var skip = checked((page - 1) * pageSize);
        var records = await repository.GetPageAsync(buildingId, from, to, skip, pageSize, cancellationToken);

        return new PagedResponse<EnergyRecordDto>(
            records.Select(ToDto).ToArray(),
            page,
            pageSize,
            totalCount,
            (int)Math.Ceiling(totalCount / (double)pageSize));
    }

    public async Task<EnergyRecordDto?> GetByIdAsync(long id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Record ID must be positive.");
        }

        var record = await repository.GetByIdAsync(id, cancellationToken);
        return record is null ? null : ToDto(record);
    }

    public async Task<EnergyRecordDto> CreateAsync(
        SaveEnergyRecordRequest request,
        CancellationToken cancellationToken)
    {
        ValidateRequest(request);
        var timestampUtc = request.Timestamp.UtcDateTime;
        await EnsureBuildingExistsAsync(request.BuildingId, cancellationToken);
        if (await repository.ExistsAtTimestampAsync(request.BuildingId, timestampUtc, null, cancellationToken))
        {
            throw new DuplicateEnergyRecordException(request.BuildingId, timestampUtc);
        }

        var record = ToEntity(request);
        await repository.AddAsync(record, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return ToDto(record);
    }

    public async Task<EnergyRecordDto?> UpdateAsync(
        long id,
        SaveEnergyRecordRequest request,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Record ID must be positive.");
        }

        ValidateRequest(request);
        var record = await repository.GetByIdAsync(id, cancellationToken);
        if (record is null)
        {
            return null;
        }

        var timestampUtc = request.Timestamp.UtcDateTime;
        await EnsureBuildingExistsAsync(request.BuildingId, cancellationToken);
        if (await repository.ExistsAtTimestampAsync(request.BuildingId, timestampUtc, id, cancellationToken))
        {
            throw new DuplicateEnergyRecordException(request.BuildingId, timestampUtc);
        }

        ApplyRequest(record, request);
        await repository.SaveChangesAsync(cancellationToken);
        return ToDto(record);
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Record ID must be positive.");
        }

        var record = await repository.GetByIdAsync(id, cancellationToken);
        if (record is null)
        {
            return false;
        }

        repository.Remove(record);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<EnergyConsumptionSummaryDto> GetSummaryAsync(
        int? buildingId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        CancellationToken cancellationToken)
    {
        ValidateFilter(buildingId, fromUtc, toUtc);
        await EnsureBuildingExistsAsync(buildingId, cancellationToken);

        var summary = await repository.GetSummaryAsync(
            buildingId,
            fromUtc?.UtcDateTime,
            toUtc?.UtcDateTime,
            cancellationToken);

        return new EnergyConsumptionSummaryDto(
            buildingId,
            fromUtc?.ToUniversalTime(),
            toUtc?.ToUniversalTime(),
            summary.RecordCount,
            summary.TotalConsumptionKwh,
            summary.AverageDailyConsumptionKwh,
            summary.LatestReadingUtc is null ? null : ToUtcOffset(summary.LatestReadingUtc.Value));
    }

    private async Task EnsureBuildingExistsAsync(int? buildingId, CancellationToken cancellationToken)
    {
        if (buildingId is not null
            && !await repository.BuildingExistsAsync(buildingId.Value, cancellationToken))
        {
            throw new BuildingNotFoundException(buildingId.Value);
        }
    }

    private static void ValidateFilter(int? buildingId, DateTimeOffset? fromUtc, DateTimeOffset? toUtc)
    {
        if (buildingId is <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(buildingId), "Building ID must be positive.");
        }

        if (fromUtc > toUtc)
        {
            throw new ArgumentException("fromUtc must be earlier than or equal to toUtc.");
        }
    }

    private static void ValidateRequest(SaveEnergyRecordRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.BuildingId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(request.BuildingId), "Building ID must be positive.");
        }

        if (request.Timestamp == default)
        {
            throw new ArgumentException("Timestamp is required.", nameof(request.Timestamp));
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

        if (request.EnergyConsumptionKwh is < 0m or > 100000m)
        {
            throw new ArgumentOutOfRangeException(nameof(request.EnergyConsumptionKwh), "Energy consumption must be between 0 and 100,000 kWh.");
        }
    }

    private static EnergyConsumptionRecord ToEntity(SaveEnergyRecordRequest request)
    {
        var record = new EnergyConsumptionRecord();
        ApplyRequest(record, request);
        return record;
    }

    private static void ApplyRequest(EnergyConsumptionRecord record, SaveEnergyRecordRequest request)
    {
        var timestampUtc = request.Timestamp.UtcDateTime;
        record.BuildingId = request.BuildingId;
        record.Timestamp = timestampUtc;
        record.Temperature = request.Temperature;
        record.Humidity = request.Humidity;
        record.Occupancy = request.Occupancy;
        record.HourOfDay = timestampUtc.Hour;
        record.DayOfWeek = (int)timestampUtc.DayOfWeek;
        record.IsWeekend = timestampUtc.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        record.EnergyConsumptionKwh = request.EnergyConsumptionKwh;
    }

    private static EnergyRecordDto ToDto(EnergyConsumptionRecord record) => new(
        record.Id,
        ToUtcOffset(record.Timestamp),
        record.BuildingId,
        record.Temperature,
        record.Humidity,
        record.Occupancy,
        record.HourOfDay,
        record.DayOfWeek,
        record.IsWeekend,
        record.EnergyConsumptionKwh);

    private static DateTimeOffset ToUtcOffset(DateTime timestamp) =>
        new(DateTime.SpecifyKind(timestamp, DateTimeKind.Utc));
}
