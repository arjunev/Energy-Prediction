namespace EnergyPrediction.Domain.Entities;

/// <summary>A persisted forecast and the input values available when it was produced.</summary>
public sealed class PredictionRecord
{
    public long Id { get; set; }

    public int BuildingId { get; set; }

    public DateTime PredictionTimestamp { get; set; }

    public decimal Temperature { get; set; }

    public decimal Humidity { get; set; }

    public int Occupancy { get; set; }

    public int HourOfDay { get; set; }

    public int DayOfWeek { get; set; }

    public bool IsWeekend { get; set; }

    public decimal PreviousHourConsumptionKwh { get; set; }

    public decimal PreviousDaySameHourConsumptionKwh { get; set; }

    public decimal PredictedEnergyConsumptionKwh { get; set; }

    public decimal? ActualEnergyConsumptionKwh { get; set; }

    public string ModelName { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Building Building { get; set; } = null!;
}
