namespace EnergyPrediction.Application.DTOs;

public sealed record EnergyRecordDto(
    long Id,
    DateTimeOffset Timestamp,
    int BuildingId,
    decimal Temperature,
    decimal Humidity,
    int Occupancy,
    int HourOfDay,
    int DayOfWeek,
    bool IsWeekend,
    decimal EnergyConsumptionKwh);
