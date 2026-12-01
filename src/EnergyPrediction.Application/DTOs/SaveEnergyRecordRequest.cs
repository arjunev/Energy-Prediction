using System.ComponentModel.DataAnnotations;

namespace EnergyPrediction.Application.DTOs;

public sealed class SaveEnergyRecordRequest
{
    [Range(1, int.MaxValue)]
    public int BuildingId { get; init; }

    public DateTimeOffset Timestamp { get; init; }

    [Range(typeof(decimal), "-80", "80")]
    public decimal Temperature { get; init; }

    [Range(typeof(decimal), "0", "100")]
    public decimal Humidity { get; init; }

    [Range(0, 100000)]
    public int Occupancy { get; init; }

    [Range(typeof(decimal), "0", "100000")]
    public decimal EnergyConsumptionKwh { get; init; }
}
