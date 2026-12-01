namespace EnergyPrediction.Application.DTOs;

public sealed record PredictionHistoryDto(
    long Id,
    int BuildingId,
    DateTimeOffset PredictionTimestamp,
    decimal Temperature,
    decimal Humidity,
    int Occupancy,
    int HourOfDay,
    int DayOfWeek,
    bool IsWeekend,
    decimal PredictedEnergyConsumptionKwh,
    decimal? ActualEnergyConsumptionKwh,
    string ModelName,
    DateTimeOffset CreatedAtUtc);
