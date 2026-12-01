using EnergyPrediction.Application.DTOs;

namespace EnergyPrediction.Application.Interfaces;

public interface IEnergyConsumptionService
{
    Task<PagedResponse<EnergyRecordDto>> GetPageAsync(
        int? buildingId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        int page,
        int pageSize,
        CancellationToken cancellationToken);

    Task<EnergyRecordDto?> GetByIdAsync(long id, CancellationToken cancellationToken);

    Task<EnergyRecordDto> CreateAsync(SaveEnergyRecordRequest request, CancellationToken cancellationToken);

    Task<EnergyRecordDto?> UpdateAsync(long id, SaveEnergyRecordRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken);

    Task<EnergyConsumptionSummaryDto> GetSummaryAsync(
        int? buildingId,
        DateTimeOffset? fromUtc,
        DateTimeOffset? toUtc,
        CancellationToken cancellationToken);
}
