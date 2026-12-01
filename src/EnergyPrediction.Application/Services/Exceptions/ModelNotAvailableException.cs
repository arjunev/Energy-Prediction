namespace EnergyPrediction.Application.Services.Exceptions;

public sealed class ModelNotAvailableException(string message)
    : Exception(message);
