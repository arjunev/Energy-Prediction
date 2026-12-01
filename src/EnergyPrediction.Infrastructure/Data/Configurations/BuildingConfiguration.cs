using EnergyPrediction.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EnergyPrediction.Infrastructure.Data.Configurations;

internal sealed class BuildingConfiguration : IEntityTypeConfiguration<Building>
{
    public void Configure(EntityTypeBuilder<Building> builder)
    {
        builder.ToTable("Buildings", table =>
            table.HasCheckConstraint("CK_Buildings_Name_NotBlank", "LEN(LTRIM(RTRIM([Name]))) > 0"));

        builder.HasKey(building => building.Id);

        builder.Property(building => building.Name)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(building => building.Location)
            .HasMaxLength(250);

        builder.Property(building => building.CreatedAtUtc)
            .HasColumnType("datetime2(0)");

        builder.HasIndex(building => building.Name);
    }
}
