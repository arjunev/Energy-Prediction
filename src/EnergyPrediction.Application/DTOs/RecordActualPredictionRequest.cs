using System.ComponentModel.DataAnnotations;

namespace EnergyPrediction.Application.DTOs;

public sealed class RecordActualPredictionRequest
{
    [Range(typeof(decimal), "0", "100000")]
    public decimal ActualEnergyConsumptionKwh { get; init; }
}
