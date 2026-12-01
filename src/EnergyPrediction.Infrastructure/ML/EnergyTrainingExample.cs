namespace EnergyPrediction.Infrastructure.ML;

/// <summary>Features for a target hour without previous-consumption lag values.</summary>
public sealed record EnergyTrainingExample(
    int BuildingId,
    DateTime TargetTimestampUtc,
    float Temperature,
    float Humidity,
    float Occupancy,
    float HourOfDay,
    float DayOfWeek,
    float IsWeekend,
    float LabelEnergyConsumptionKwh)
{
    public EnergyModelInput ToModelInput() => new()
    {
        Features =
        [
            Temperature,
            Humidity,
            Occupancy,
            HourOfDay,
            DayOfWeek,
            IsWeekend
        ],
        EnergyConsumptionKwh = LabelEnergyConsumptionKwh
    };
}
