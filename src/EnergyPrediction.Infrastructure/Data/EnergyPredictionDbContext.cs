using EnergyPrediction.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EnergyPrediction.Infrastructure.Data;

public sealed class EnergyPredictionDbContext(DbContextOptions<EnergyPredictionDbContext> options)
    : DbContext(options)
{
    public DbSet<Building> Buildings => Set<Building>();

    public DbSet<EnergyConsumptionRecord> EnergyConsumptionRecords => Set<EnergyConsumptionRecord>();

    public DbSet<PredictionRecord> PredictionRecords => Set<PredictionRecord>();

    public DbSet<ModelTrainingMetrics> ModelTrainingMetrics => Set<ModelTrainingMetrics>();

    public DbSet<ApplicationUser> ApplicationUsers => Set<ApplicationUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(EnergyPredictionDbContext).Assembly);
    }
}
