using EnergyPrediction.Application.Interfaces;
using EnergyPrediction.Domain.Entities;
using EnergyPrediction.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EnergyPrediction.Infrastructure.Repositories;

public sealed class EnergyPredictionRepository(EnergyPredictionDbContext dbContext)
    : IEnergyPredictionRepository
{
    public async Task AddAsync(PredictionRecord record, CancellationToken cancellationToken)
    {
        await dbContext.PredictionRecords.AddAsync(record, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);

    public async Task<IReadOnlyList<PredictionRecord>> GetHistoryPageAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        int skip,
        int take,
        CancellationToken cancellationToken)
    {
        var query = Filter(buildingId, fromUtc, toUtc);
        return await query
            .AsNoTracking()
            .OrderByDescending(record => record.PredictionTimestamp)
            .ThenByDescending(record => record.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountHistoryAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken) =>
        Filter(buildingId, fromUtc, toUtc).CountAsync(cancellationToken);

    public Task<PredictionRecord?> GetLatestAsync(
        int? buildingId,
        CancellationToken cancellationToken)
    {
        var query = dbContext.PredictionRecords.AsNoTracking();
        if (buildingId is not null)
        {
            query = query.Where(record => record.BuildingId == buildingId.Value);
        }

        return query
            .OrderByDescending(record => record.PredictionTimestamp)
            .ThenByDescending(record => record.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<PredictionRecord?> GetByIdAsync(long id, CancellationToken cancellationToken) =>
        dbContext.PredictionRecords
            .FirstOrDefaultAsync(record => record.Id == id, cancellationToken);

    private IQueryable<PredictionRecord> Filter(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc)
    {
        var query = dbContext.PredictionRecords.AsQueryable();

        if (buildingId is not null)
        {
            query = query.Where(record => record.BuildingId == buildingId.Value);
        }

        if (fromUtc is not null)
        {
            query = query.Where(record => record.PredictionTimestamp >= fromUtc.Value);
        }

        if (toUtc is not null)
        {
            query = query.Where(record => record.PredictionTimestamp <= toUtc.Value);
        }

        return query;
    }
}
