namespace EnergyPrediction.Domain.Entities;

/// <summary>One hourly building-meter reading. Timestamps are stored in UTC.</summary>
public sealed class EnergyConsumptionRecord
{
    public long Id { get; set; }

    public DateTime Timestamp { get; set; }

    public int BuildingId { get; set; }

    public decimal Temperature { get; set; }

    public decimal Humidity { get; set; }

    public int Occupancy { get; set; }

    public int HourOfDay { get; set; }

    /// <summary>Uses the .NET DayOfWeek convention: Sunday = 0 through Saturday = 6.</summary>
    public int DayOfWeek { get; set; }

    public bool IsWeekend { get; set; }

    public decimal EnergyConsumptionKwh { get; set; }

    public Building Building { get; set; } = null!;
}
