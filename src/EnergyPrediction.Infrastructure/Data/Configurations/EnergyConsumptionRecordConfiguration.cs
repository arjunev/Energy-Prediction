using EnergyPrediction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnergyPrediction.Infrastructure.Data.Configurations;

internal sealed class EnergyConsumptionRecordConfiguration : IEntityTypeConfiguration<EnergyConsumptionRecord>
{
    public void Configure(EntityTypeBuilder<EnergyConsumptionRecord> builder)
    {
        builder.ToTable("EnergyConsumptionRecords", table =>
        {
            table.HasCheckConstraint("CK_EnergyRecords_Humidity", "[Humidity] >= 0 AND [Humidity] <= 100");
            table.HasCheckConstraint("CK_EnergyRecords_Occupancy", "[Occupancy] >= 0");
            table.HasCheckConstraint("CK_EnergyRecords_HourOfDay", "[HourOfDay] >= 0 AND [HourOfDay] <= 23");
            table.HasCheckConstraint("CK_EnergyRecords_DayOfWeek", "[DayOfWeek] >= 0 AND [DayOfWeek] <= 6");
            table.HasCheckConstraint("CK_EnergyRecords_Consumption", "[EnergyConsumptionKwh] >= 0");
        });

        builder.HasKey(record => record.Id);

        builder.Property(record => record.Timestamp)
            .HasColumnType("datetime2(0)")
            .IsRequired();

        builder.Property(record => record.Temperature).HasPrecision(6, 2);
        builder.Property(record => record.Humidity).HasPrecision(5, 2);
        builder.Property(record => record.EnergyConsumptionKwh).HasPrecision(12, 3);

        builder.HasOne(record => record.Building)
            .WithMany(building => building.EnergyConsumptionRecords)
            .HasForeignKey(record => record.BuildingId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(record => new { record.BuildingId, record.Timestamp })
            .IsUnique()
            .HasDatabaseName("UX_EnergyRecords_Building_Timestamp");

        builder.HasIndex(record => record.Timestamp)
            .HasDatabaseName("IX_EnergyRecords_Timestamp");
    }
}
