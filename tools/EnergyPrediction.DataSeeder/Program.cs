using System.Text.Json;
using EnergyPrediction.Domain.Entities;
using EnergyPrediction.Infrastructure.Data;
using EnergyPrediction.Infrastructure.Dataset;
using Microsoft.EntityFrameworkCore;

const string defaultBuildingName = "Sample Commercial Building";
const string defaultCsvPath = "data/synthetic-energy-consumption.csv";

var csvPath = GetOption(args, "--csv") ?? defaultCsvPath;
var buildingName = GetOption(args, "--building-name") ?? defaultBuildingName;
var buildingLocation = GetOption(args, "--building-location");
var seedText = GetOption(args, "--seed");
var seed = seedText is null ? SyntheticEnergyDatasetGenerator.DefaultSeed : int.Parse(seedText);
var shouldSeedDatabase = args.Contains("--seed-db", StringComparer.OrdinalIgnoreCase);
var endHourUtc = SyntheticEnergyDatasetGenerator.GetCurrentCompletedHourUtc();
var generator = new SyntheticEnergyDatasetGenerator();
var records = generator.Generate(buildingId: 1, endHourUtc, seed);

if (shouldSeedDatabase)
{
    var connectionString = GetConnectionString();
    var options = new DbContextOptionsBuilder<EnergyPredictionDbContext>()
        .UseSqlServer(connectionString, sqlServer => sqlServer.EnableRetryOnFailure())
        .Options;

    await using var dbContext = new EnergyPredictionDbContext(options);
    await dbContext.Database.MigrateAsync();

    var building = await dbContext.Buildings.SingleOrDefaultAsync(item => item.Name == buildingName);
    if (building is null)
    {
        building = new Building { Name = buildingName, Location = buildingLocation };
        dbContext.Buildings.Add(building);
        await dbContext.SaveChangesAsync();
    }

    records = generator.Generate(building.Id, endHourUtc, seed);
    var existingTimestamps = await dbContext.EnergyConsumptionRecords
        .Where(record => record.BuildingId == building.Id)
        .Select(record => record.Timestamp)
        .ToHashSetAsync();

    var newRecords = records
        .Where(record => !existingTimestamps.Contains(record.Timestamp))
        .Select(record => new EnergyConsumptionRecord
        {
            Timestamp = record.Timestamp,
            BuildingId = record.BuildingId,
            Temperature = record.Temperature,
            Humidity = record.Humidity,
            Occupancy = record.Occupancy,
            HourOfDay = record.HourOfDay,
            DayOfWeek = record.DayOfWeek,
            IsWeekend = record.IsWeekend,
            EnergyConsumptionKwh = record.EnergyConsumptionKwh
        })
        .ToArray();

    dbContext.EnergyConsumptionRecords.AddRange(newRecords);
    await dbContext.SaveChangesAsync();
    Console.WriteLine($"Database seeded: {newRecords.Length} new hourly records for '{building.Name}'.");
}

await new EnergyDatasetCsvWriter().WriteAsync(csvPath, records);
Console.WriteLine($"CSV written: {Path.GetFullPath(csvPath)}");
Console.WriteLine($"Synthetic records: {records.Count:N0}; time range: {records[0].Timestamp:O} to {records[^1].Timestamp:O}.");
Console.WriteLine("These are generated demonstration data, not measured building readings.");

static string? GetOption(string[] args, string name)
{
    var optionIndex = Array.FindIndex(args, argument => string.Equals(argument, name, StringComparison.OrdinalIgnoreCase));
    if (optionIndex < 0)
    {
        return null;
    }

    if (optionIndex + 1 >= args.Length || args[optionIndex + 1].StartsWith("--", StringComparison.Ordinal))
    {
        throw new ArgumentException($"Option {name} requires a value.");
    }

    return args[optionIndex + 1];
}

static string GetConnectionString()
{
    var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
    if (!string.IsNullOrWhiteSpace(connectionString))
    {
        return connectionString;
    }

    var appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
    using var document = JsonDocument.Parse(File.ReadAllText(appSettingsPath));
    if (document.RootElement.TryGetProperty("ConnectionStrings", out var connectionStrings)
        && connectionStrings.TryGetProperty("DefaultConnection", out var value)
        && !string.IsNullOrWhiteSpace(value.GetString()))
    {
        return value.GetString()!;
    }

    throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing from appsettings.json and the environment.");
}
