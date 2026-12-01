using EnergyPrediction.Domain.Entities;

namespace EnergyPrediction.Infrastructure.Dataset;

/// <summary>Creates reproducible, illustrative hourly records; the output is not measured building data.</summary>
public sealed class SyntheticEnergyDatasetGenerator
{
    public const int DefaultSeed = 20261127;

    public IReadOnlyList<EnergyConsumptionRecord> Generate(
        int buildingId,
        DateTime endHourUtc,
        int seed = DefaultSeed)
    {
        if (buildingId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(buildingId), "Building ID must be positive.");
        }

        if (endHourUtc.Kind != DateTimeKind.Utc)
        {
            throw new ArgumentException("The end time must be UTC.", nameof(endHourUtc));
        }

        var endExclusiveUtc = new DateTime(
            endHourUtc.Year,
            endHourUtc.Month,
            endHourUtc.Day,
            endHourUtc.Hour,
            0,
            0,
            DateTimeKind.Utc);
        var startUtc = endExclusiveUtc.AddMonths(-6);
        var random = new Random(seed);
        var records = new List<EnergyConsumptionRecord>();

        for (var timestamp = startUtc; timestamp < endExclusiveUtc; timestamp = timestamp.AddHours(1))
        {
            var hour = timestamp.Hour;
            var dayOfWeek = (int)timestamp.DayOfWeek;
            var isWeekend = timestamp.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            var isWorkingHours = !isWeekend && hour is >= 7 and <= 19;
            var occupancy = GenerateOccupancy(random, hour, isWeekend, isWorkingHours);
            var temperature = GenerateTemperature(random, timestamp);
            var humidity = Math.Clamp(54d - (temperature - 20d) * 0.65d + (random.NextDouble() - 0.5d) * 16d, 25d, 85d);
            var coolingLoad = Math.Max(0d, temperature - 22d) * 3.2d;
            var heatingLoad = Math.Max(0d, 18d - temperature) * 2.4d;
            var scheduleLoad = isWorkingHours ? 44d : isWeekend ? 22d : 27d;
            var occupancyLoad = occupancy * 0.19d;
            var dailyCycle = hour is >= 6 and <= 21 ? Math.Sin((hour - 6d) / 15d * Math.PI) * 5d : 0d;
            var noise = (random.NextDouble() - 0.5d) * 14d;
            var consumption = Math.Max(12d, scheduleLoad + occupancyLoad + coolingLoad + heatingLoad + dailyCycle + noise);

            records.Add(new EnergyConsumptionRecord
            {
                Id = records.Count + 1,
                Timestamp = timestamp,
                BuildingId = buildingId,
                Temperature = decimal.Round((decimal)temperature, 2),
                Humidity = decimal.Round((decimal)humidity, 2),
                Occupancy = occupancy,
                HourOfDay = hour,
                DayOfWeek = dayOfWeek,
                IsWeekend = isWeekend,
                EnergyConsumptionKwh = decimal.Round((decimal)consumption, 3)
            });
        }

        return records;
    }

    public static DateTime GetCurrentCompletedHourUtc()
    {
        var now = DateTime.UtcNow;
        return new DateTime(now.Year, now.Month, now.Day, now.Hour, 0, 0, DateTimeKind.Utc);
    }

    private static int GenerateOccupancy(Random random, int hour, bool isWeekend, bool isWorkingHours)
    {
        if (isWeekend)
        {
            return hour is >= 9 and <= 16 ? random.Next(8, 36) : random.Next(0, 9);
        }

        if (!isWorkingHours)
        {
            return hour is >= 5 and <= 6 or >= 20 and <= 22 ? random.Next(3, 18) : random.Next(0, 8);
        }

        var normalizedHour = Math.Clamp((hour - 7) / 12d, 0d, 1d);
        var workdayProfile = Math.Sin(normalizedHour * Math.PI);
        var occupancy = (int)Math.Round(22d + workdayProfile * 118d + (random.NextDouble() - 0.5d) * 32d);
        return Math.Clamp(occupancy, 10, 160);
    }

    private static double GenerateTemperature(Random random, DateTime timestampUtc)
    {
        var dayOfYear = timestampUtc.DayOfYear;
        var seasonal = 13d + 11d * Math.Sin((dayOfYear - 105d) / 365.25d * 2d * Math.PI);
        var daily = 3.5d * Math.Sin((timestampUtc.Hour - 8d) / 24d * 2d * Math.PI);
        var variation = (random.NextDouble() - 0.5d) * 3d;
        return Math.Clamp(seasonal + daily + variation, -5d, 38d);
    }
}
