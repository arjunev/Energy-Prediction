namespace EnergyPrediction.Application.Services.Exceptions;

public sealed class InsufficientTrainingDataException(string message)
    : Exception(message);
