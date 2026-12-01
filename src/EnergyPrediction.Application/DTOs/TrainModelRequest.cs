using System.ComponentModel.DataAnnotations;

namespace EnergyPrediction.Application.DTOs;

public sealed class TrainModelRequest
{
    [Range(1, int.MaxValue)]
    public int BuildingId { get; init; } = 1;
}
