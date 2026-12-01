namespace EnergyPrediction.Application.DTOs;

public sealed record EnergyConsumptionSummaryDto(
    int? BuildingId,
    DateTimeOffset? FromUtc,
    DateTimeOffset? ToUtc,
    int RecordCount,
    decimal TotalConsumptionKwh,
    decimal AverageDailyConsumptionKwh,
    DateTimeOffset? LatestReadingUtc);
