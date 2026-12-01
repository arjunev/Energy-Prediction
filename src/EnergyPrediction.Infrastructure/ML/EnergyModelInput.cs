using Microsoft.ML.Data;

namespace EnergyPrediction.Infrastructure.ML;

/// <summary>Single-row feature vector for FastTree energy regression.</summary>
public sealed class EnergyModelInput
{
    [VectorType(6)]
    public float[] Features { get; set; } = new float[6];

    [ColumnName("Label")]
    public float EnergyConsumptionKwh { get; set; }
}
