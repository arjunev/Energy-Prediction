using EnergyPrediction.Application.Services.Exceptions;
using Microsoft.ML;

namespace EnergyPrediction.Infrastructure.ML;

/// <summary>Thread-safe holder for the currently deployed FastTree model and prediction engine.</summary>
public sealed class FastTreeModelProvider
{
    private readonly object _sync = new();
    private readonly string _modelPath;
    private readonly MLContext _mlContext = new();
    private PredictionEngine<EnergyModelInput, EnergyModelOutput>? _predictionEngine;

    public FastTreeModelProvider(string modelPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(modelPath);
        _modelPath = Path.GetFullPath(modelPath);
        ReloadIfAvailable();
    }

    public float Predict(EnergyModelInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        lock (_sync)
        {
            if (_predictionEngine is null)
            {
                throw new ModelNotAvailableException(
                    "No trained energy model is available. Train a model before requesting predictions.");
            }

            return _predictionEngine.Predict(input).PredictedEnergyConsumptionKwh;
        }
    }

    public void ReloadIfAvailable()
    {
        lock (_sync)
        {
            if (!File.Exists(_modelPath))
            {
                _predictionEngine = null;
                return;
            }

            var model = _mlContext.Model.Load(_modelPath, out _);
            _predictionEngine = _mlContext.Model.CreatePredictionEngine<EnergyModelInput, EnergyModelOutput>(model);
        }
    }
}
