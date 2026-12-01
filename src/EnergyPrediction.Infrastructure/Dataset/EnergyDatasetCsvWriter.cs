using System.Globalization;
using EnergyPrediction.Domain.Entities;

namespace EnergyPrediction.Infrastructure.Dataset;

public sealed class EnergyDatasetCsvWriter
{
    public async Task WriteAsync(
        string filePath,
        IEnumerable<EnergyConsumptionRecord> records,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(records);

        var fullPath = Path.GetFullPath(filePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        await using var stream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
        await using var writer = new StreamWriter(stream);
        await writer.WriteLineAsync("Id,Timestamp,BuildingId,Temperature,Humidity,Occupancy,HourOfDay,DayOfWeek,IsWeekend,EnergyConsumptionKwh");

        foreach (var record in records)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var line = string.Join(",",
                record.Id.ToString(CultureInfo.InvariantCulture),
                record.Timestamp.ToString("O", CultureInfo.InvariantCulture),
                record.BuildingId.ToString(CultureInfo.InvariantCulture),
                record.Temperature.ToString(CultureInfo.InvariantCulture),
                record.Humidity.ToString(CultureInfo.InvariantCulture),
                record.Occupancy.ToString(CultureInfo.InvariantCulture),
                record.HourOfDay.ToString(CultureInfo.InvariantCulture),
                record.DayOfWeek.ToString(CultureInfo.InvariantCulture),
                record.IsWeekend.ToString(CultureInfo.InvariantCulture),
                record.EnergyConsumptionKwh.ToString(CultureInfo.InvariantCulture));
            await writer.WriteLineAsync(line);
        }

        await writer.FlushAsync(cancellationToken);
    }
}
