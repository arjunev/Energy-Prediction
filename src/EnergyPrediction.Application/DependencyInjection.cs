using EnergyPrediction.Application.Interfaces;
using EnergyPrediction.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EnergyPrediction.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IEnergyConsumptionService, EnergyConsumptionService>();
        return services;
    }
}
