using EnergyPrediction.Application.Services.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace EnergyPrediction.API.Middleware;

public sealed class ApiExceptionMiddleware(
    RequestDelegate next,
    ILogger<ApiExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // The client disconnected; there is no response to write.
        }
        catch (Exception exception)
        {
            var (statusCode, title, detail) = MapException(exception);
            if (statusCode >= StatusCodes.Status500InternalServerError)
            {
                logger.LogError(exception, "Unhandled API error for {Path}", context.Request.Path);
            }
            else
            {
                logger.LogWarning(exception, "Request rejected for {Path}", context.Request.Path);
            }

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path,
                Extensions = { ["traceId"] = context.TraceIdentifier }
            }, context.RequestAborted);
        }
    }

    private static (int StatusCode, string Title, string Detail) MapException(Exception exception) => exception switch
    {
        BuildingNotFoundException => (StatusCodes.Status404NotFound, "Building not found", exception.Message),
        ModelNotAvailableException => (StatusCodes.Status503ServiceUnavailable, "Prediction model unavailable", exception.Message),
        InsufficientTrainingDataException => (StatusCodes.Status422UnprocessableEntity, "Insufficient training data", exception.Message),
        ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request", exception.Message),
        DuplicateEnergyRecordException => (StatusCodes.Status409Conflict, "Duplicate energy reading", exception.Message),
        _ => (StatusCodes.Status500InternalServerError, "Unexpected server error", "The request could not be completed.")
    };
}
