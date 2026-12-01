using EnergyPrediction.Domain.Entities;
using EnergyPrediction.Infrastructure.ML;

namespace EnergyPrediction.Tests;

public sealed class EnergyTrainingDataBuilderTests
{
    [Fact]
    public void Build_UsesTargetHourConditionsAndConsumption()
    {
        var start = new DateTime(2026, 11, 27, 0, 0, 0, DateTimeKind.Utc);
        var records = Enumerable.Range(0, 26).Select(hour => new EnergyConsumptionRecord
        {
            Id = hour + 1,
            BuildingId = 1,
            Timestamp = start.AddHours(hour),
            Temperature = 20 + hour % 3,
            Humidity = 50,
            Occupancy = 20,
            HourOfDay = start.AddHours(hour).Hour,
            DayOfWeek = (int)start.AddHours(hour).DayOfWeek,
            IsWeekend = false,
            EnergyConsumptionKwh = 100 + hour
        }).ToArray();

        var examples = new EnergyTrainingDataBuilder().Build(records);

        Assert.Equal(26, examples.Count);
        var target = Assert.Single(examples, example => example.TargetTimestampUtc == start.AddHours(25));
        var modelInput = target.ToModelInput();

        Assert.Equal(125f, modelInput.EnergyConsumptionKwh);
        Assert.Equal(6, modelInput.Features.Length);
    }

    [Fact]
    public void Build_IncludesEveryTargetRow()
    {
        var start = new DateTime(2026, 11, 27, 0, 0, 0, DateTimeKind.Utc);
        var records = new[]
        {
            EnergyRecord(start, 50),
            EnergyRecord(start.AddHours(24), 74)
        };

        var examples = new EnergyTrainingDataBuilder().Build(records);

        Assert.Equal(2, examples.Count);
    }

    private static EnergyConsumptionRecord EnergyRecord(DateTime timestamp, decimal consumption) => new()
    {
        BuildingId = 1,
        Timestamp = timestamp,
        Temperature = 21,
        Humidity = 50,
        Occupancy = 30,
        HourOfDay = timestamp.Hour,
        DayOfWeek = (int)timestamp.DayOfWeek,
        IsWeekend = timestamp.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday,
        EnergyConsumptionKwh = consumption
    };
}
