using EnergyPrediction.Infrastructure.Data;
using EnergyPrediction.Application.Interfaces;
using EnergyPrediction.Infrastructure.ML;
using EnergyPrediction.Infrastructure.Repositories;
using EnergyPrediction.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EnergyPrediction.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        string contentRootPath)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<EnergyPredictionDbContext>(options =>
            options.UseSqlServer(connectionString, sqlServer => sqlServer.EnableRetryOnFailure()));
        services.AddScoped<IEnergyConsumptionRepository, EnergyConsumptionRepository>();
        services.AddScoped<IEnergyPredictionRepository, EnergyPredictionRepository>();
        services.AddScoped<IPredictionHistoryService, PredictionHistoryService>();

        var configuredModelPath = configuration["ML:ModelPath"]
            ?? Path.Combine("..", "..", "..", "artifacts", "energy-consumption-model.zip");
        var modelPath = Path.GetFullPath(Path.IsPathRooted(configuredModelPath)
            ? configuredModelPath
            : Path.Combine(contentRootPath, configuredModelPath));
        services.AddSingleton(new FastTreeModelProvider(modelPath));
        services.AddSingleton<FastTreeEnergyModelTrainer>();
        services.AddSingleton<EnergyModelEvaluator>();
        services.AddScoped<IEnergyPredictionService>(serviceProvider => new EnergyPredictionService(
            serviceProvider.GetRequiredService<EnergyPredictionDbContext>(),
            serviceProvider.GetRequiredService<FastTreeEnergyModelTrainer>(),
            serviceProvider.GetRequiredService<EnergyModelEvaluator>(),
            serviceProvider.GetRequiredService<FastTreeModelProvider>(),
            modelPath,
            serviceProvider.GetRequiredService<IEnergyPredictionRepository>()));

        return services;
    }
}
