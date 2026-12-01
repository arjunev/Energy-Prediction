namespace EnergyPrediction.Application.Services.Exceptions;

public sealed class BuildingNotFoundException(int buildingId)
    : Exception($"Building with ID {buildingId} was not found.");
