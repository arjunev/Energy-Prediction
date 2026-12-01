namespace EnergyPrediction.Application.DTOs;

public sealed record PredictionHistoryPagedResponse(
    IReadOnlyList<PredictionHistoryDto> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
