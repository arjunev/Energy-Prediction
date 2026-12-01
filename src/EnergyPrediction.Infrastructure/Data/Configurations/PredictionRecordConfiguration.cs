using EnergyPrediction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnergyPrediction.Infrastructure.Data.Configurations;

internal sealed class PredictionRecordConfiguration : IEntityTypeConfiguration<PredictionRecord>
{
    public void Configure(EntityTypeBuilder<PredictionRecord> builder)
    {
        builder.ToTable("PredictionRecords", table =>
        {
            table.HasCheckConstraint("CK_PredictionRecords_Humidity", "[Humidity] >= 0 AND [Humidity] <= 100");
            table.HasCheckConstraint("CK_PredictionRecords_Occupancy", "[Occupancy] >= 0");
            table.HasCheckConstraint("CK_PredictionRecords_HourOfDay", "[HourOfDay] >= 0 AND [HourOfDay] <= 23");
            table.HasCheckConstraint("CK_PredictionRecords_DayOfWeek", "[DayOfWeek] >= 0 AND [DayOfWeek] <= 6");
            table.HasCheckConstraint("CK_PredictionRecords_PredictedEnergy", "[PredictedEnergyConsumptionKwh] >= 0");
            table.HasCheckConstraint("CK_PredictionRecords_ActualEnergy", "[ActualEnergyConsumptionKwh] IS NULL OR [ActualEnergyConsumptionKwh] >= 0");
        });

        builder.HasKey(prediction => prediction.Id);

        builder.Property(prediction => prediction.PredictionTimestamp)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        builder.Property(prediction => prediction.Temperature).HasPrecision(6, 2);
        builder.Property(prediction => prediction.Humidity).HasPrecision(5, 2);
        builder.Property(prediction => prediction.PreviousHourConsumptionKwh).HasPrecision(12, 3);
        builder.Property(prediction => prediction.PreviousDaySameHourConsumptionKwh).HasPrecision(12, 3);
        builder.Property(prediction => prediction.PredictedEnergyConsumptionKwh).HasPrecision(12, 3);
        builder.Property(prediction => prediction.ActualEnergyConsumptionKwh).HasPrecision(12, 3);
        builder.Property(prediction => prediction.ModelName)
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(prediction => prediction.CreatedAtUtc)
            .HasColumnType("datetime2(0)");

        builder.HasOne(prediction => prediction.Building)
            .WithMany(building => building.PredictionRecords)
            .HasForeignKey(prediction => prediction.BuildingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(prediction => new { prediction.BuildingId, prediction.PredictionTimestamp })
            .HasDatabaseName("IX_PredictionRecords_Building_Timestamp");

        builder.HasIndex(prediction => prediction.CreatedAtUtc)
            .HasDatabaseName("IX_PredictionRecords_CreatedAtUtc");
    }
}
