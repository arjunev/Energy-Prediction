namespace EnergyPrediction.Application.Services.Exceptions;

public sealed class DuplicateEnergyRecordException(int buildingId, DateTime timestampUtc)
    : Exception($"Building {buildingId} already has an energy record at {timestampUtc:O}.");
