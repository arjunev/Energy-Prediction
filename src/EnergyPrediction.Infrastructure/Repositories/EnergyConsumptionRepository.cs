using EnergyPrediction.Application.Interfaces;
using EnergyPrediction.Domain.Entities;
using EnergyPrediction.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnergyPrediction.Infrastructure.Repositories;

public sealed class EnergyConsumptionRepository(EnergyPredictionDbContext dbContext)
    : IEnergyConsumptionRepository
{
    public async Task<IReadOnlyList<EnergyConsumptionRecord>> GetPageAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        return await Filter(buildingId, fromUtc, toUtc)
            .AsNoTracking()
            .OrderByDescending(record => record.Timestamp)
            .ThenByDescending(record => record.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken) =>
        Filter(buildingId, fromUtc, toUtc).CountAsync(cancellationToken);

    public Task<EnergyConsumptionRecord?> GetByIdAsync(long id, CancellationToken cancellationToken) =>
        dbContext.EnergyConsumptionRecords
            .SingleOrDefaultAsync(record => record.Id == id, cancellationToken);

    public Task<bool> BuildingExistsAsync(int buildingId, CancellationToken cancellationToken) =>
        dbContext.Buildings.AnyAsync(building => building.Id == buildingId, cancellationToken);

    public Task<bool> ExistsAtTimestampAsync(
        int buildingId,
        DateTime timestampUtc,
        long? exceptRecordId,
        CancellationToken cancellationToken) =>
        dbContext.EnergyConsumptionRecords.AnyAsync(record =>
            record.BuildingId == buildingId
            && record.Timestamp == timestampUtc
            && (exceptRecordId == null || record.Id != exceptRecordId), cancellationToken);

    public async Task<EnergyRecordSummaryData> GetSummaryAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken)
    {
        var query = Filter(buildingId, fromUtc, toUtc);
        var totals = await query
            .GroupBy(_ => 1)
            .Select(group => new
            {
                RecordCount = group.Count(),
                TotalConsumptionKwh = group.Sum(record => record.EnergyConsumptionKwh),
                LatestReadingUtc = group.Max(record => record.Timestamp)
            })
            .SingleOrDefaultAsync(cancellationToken);

        if (totals is null)
        {
            return new EnergyRecordSummaryData(0, 0m, 0m, null);
        }

        var dailyTotals = await query
            .GroupBy(record => record.Timestamp.Date)
            .Select(group => group.Sum(record => record.EnergyConsumptionKwh))
            .ToListAsync(cancellationToken);

        var averageDailyConsumptionKwh = dailyTotals.Count == 0
            ? 0m
            : dailyTotals.Average();

        return new EnergyRecordSummaryData(
            totals.RecordCount,
            totals.TotalConsumptionKwh,
            averageDailyConsumptionKwh,
            totals.LatestReadingUtc);
    }

    public async Task AddAsync(EnergyConsumptionRecord record, CancellationToken cancellationToken)
    {
        await dbContext.EnergyConsumptionRecords.AddAsync(record, cancellationToken);
    }

    public void Remove(EnergyConsumptionRecord record) => dbContext.EnergyConsumptionRecords.Remove(record);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    private IQueryable<EnergyConsumptionRecord> Filter(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc)
    {
        var query = dbContext.EnergyConsumptionRecords.AsQueryable();

        if (buildingId is not null)
        {
            query = query.Where(record => record.BuildingId == buildingId.Value);
        }

        if (fromUtc is not null)
        {
            query = query.Where(record => record.Timestamp >= fromUtc.Value);
        }

        if (toUtc is not null)
        {
            query = query.Where(record => record.Timestamp <= toUtc.Value);
        }

        return query;
    }
}
