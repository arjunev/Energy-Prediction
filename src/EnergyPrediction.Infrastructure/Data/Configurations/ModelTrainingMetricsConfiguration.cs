using EnergyPrediction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnergyPrediction.Infrastructure.Data.Configurations;

internal sealed class ModelTrainingMetricsConfiguration : IEntityTypeConfiguration<ModelTrainingMetrics>
{
    public void Configure(EntityTypeBuilder<ModelTrainingMetrics> builder)
    {
        builder.ToTable("ModelTrainingMetrics", table =>
        {
            table.HasCheckConstraint("CK_ModelTrainingMetrics_RowCounts", "[TrainingRowCount] > 0 AND [TestRowCount] > 0");
            table.HasCheckConstraint("CK_ModelTrainingMetrics_ErrorMetrics", "[MeanAbsoluteError] >= 0 AND [RootMeanSquaredError] >= 0");
        });

        builder.HasKey(metrics => metrics.Id);

        builder.Property(metrics => metrics.ModelName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(metrics => metrics.TrainedAtUtc).HasColumnType("datetime2(0)");
        builder.Property(metrics => metrics.TrainingStartUtc).HasColumnType("datetime2(0)");
        builder.Property(metrics => metrics.TrainingEndUtc).HasColumnType("datetime2(0)");
        builder.Property(metrics => metrics.TestStartUtc).HasColumnType("datetime2(0)");
        builder.Property(metrics => metrics.TestEndUtc).HasColumnType("datetime2(0)");
        builder.Property(metrics => metrics.MeanAbsoluteError).HasPrecision(18, 6);
        builder.Property(metrics => metrics.RootMeanSquaredError).HasPrecision(18, 6);
        builder.Property(metrics => metrics.RSquared).HasPrecision(18, 6);
        builder.Property(metrics => metrics.BaselineMeanAbsoluteError).HasPrecision(18, 6);
        builder.Property(metrics => metrics.BaselineRootMeanSquaredError).HasPrecision(18, 6);

        builder.HasIndex(metrics => metrics.TrainedAtUtc)
            .HasDatabaseName("IX_ModelTrainingMetrics_TrainedAtUtc");
    }
}
