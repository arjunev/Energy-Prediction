namespace EnergyPrediction.Application.DTOs;

public sealed record PredictionInputDto(
    int BuildingId,
    DateTimeOffset PredictionTimestamp,
    decimal Temperature,
    decimal Humidity,
    int Occupancy,
    int HourOfDay,
    int DayOfWeek,
    bool IsWeekend);

public sealed record PredictionResultDto(
    decimal PredictedEnergyConsumptionKwh,
    DateTimeOffset PredictionTimestamp,
    PredictionInputDto InputParameters,
    string ModelName);
