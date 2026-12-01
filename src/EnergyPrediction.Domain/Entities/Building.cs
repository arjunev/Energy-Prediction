namespace EnergyPrediction.Domain.Entities;

public sealed class Building
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Location { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<EnergyConsumptionRecord> EnergyConsumptionRecords { get; set; } =
        new List<EnergyConsumptionRecord>();

    public ICollection<PredictionRecord> PredictionRecords { get; set; } =
        new List<PredictionRecord>();
}
