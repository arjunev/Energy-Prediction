using EnergyPrediction.Domain.Entities;

namespace EnergyPrediction.Application.Interfaces;

public interface IEnergyPredictionRepository
{
    Task AddAsync(PredictionRecord record, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<PredictionRecord>> GetHistoryPageAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        int skip,
        int take,
        CancellationToken cancellationToken);

    Task<int> CountHistoryAsync(
        int? buildingId,
        DateTime? fromUtc,
        DateTime? toUtc,
        CancellationToken cancellationToken);

    Task<PredictionRecord?> GetLatestAsync(
        int? buildingId,
        CancellationToken cancellationToken);

    Task<PredictionRecord?> GetByIdAsync(long id, CancellationToken cancellationToken);
}
