using Microsoft.ML.Data;

namespace EnergyPrediction.Infrastructure.ML;

public sealed class EnergyModelOutput
{
    [ColumnName("Score")]
    public float PredictedEnergyConsumptionKwh { get; set; }
}
