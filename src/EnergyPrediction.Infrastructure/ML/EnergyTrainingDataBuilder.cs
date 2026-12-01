using EnergyPrediction.Domain.Entities;

namespace EnergyPrediction.Infrastructure.ML;

/// <summary>Builds supervised rows directly from the conditions observed for each target hour.</summary>
public sealed class EnergyTrainingDataBuilder
{
    public IReadOnlyList<EnergyTrainingExample> Build(IEnumerable<EnergyConsumptionRecord> sourceRecords)
    {
        ArgumentNullException.ThrowIfNull(sourceRecords);

        return sourceRecords
            .Select(record => new EnergyTrainingExample(
                record.BuildingId,
                UtcTimestamp(record.Timestamp),
                (float)record.Temperature,
                (float)record.Humidity,
                record.Occupancy,
                record.HourOfDay,
                record.DayOfWeek,
                record.IsWeekend ? 1f : 0f,
                (float)record.EnergyConsumptionKwh))
            .ToList();
    }

    private static DateTime UtcTimestamp(DateTime timestamp) =>
        DateTime.SpecifyKind(timestamp, DateTimeKind.Utc);
}
