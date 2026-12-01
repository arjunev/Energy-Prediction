using EnergyPrediction.Domain.Entities;

namespace EnergyPrediction.Application.Interfaces;

public sealed record EnergyRecordSummaryData(
    int RecordCount,
    decimal TotalConsumptionKwh,
    decimal AverageDailyConsumptionKwh,
    DateTime? LatestReadingUtc);

public interface IEnergyConsumptionRepository
{
    Task<IReadOnlyList<EnergyConsumptionRecord>> GetPageAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        int skip,
        int take,
        CancellationToken cancellationToken);

    Task<int> CountAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken);

    Task<EnergyConsumptionRecord?> GetByIdAsync(long id, CancellationToken cancellationToken);

    Task<bool> BuildingExistsAsync(int buildingId, CancellationToken cancellationToken);

    Task<bool> ExistsAtTimestampAsync(
        int buildingId,
        DateTime timestampUtc,
        long? exceptRecordId,
        CancellationToken cancellationToken);

    Task<EnergyRecordSummaryData> GetSummaryAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken);

    Task AddAsync(EnergyConsumptionRecord record, CancellationToken cancellationToken);

    void Remove(EnergyConsumptionRecord record);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
