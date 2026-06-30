using System.Net;
using System.Text.Json;
using ParkingLotAPI.Domain.Exceptions;

namespace ParkingLotAPI.API.Middleware;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;

    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/problem+json";

        var (statusCode, title) = exception switch
        {
            NoAvailableSpotException => (HttpStatusCode.Conflict, "No Available Spot"),
            TicketNotFoundException => (HttpStatusCode.NotFound, "Ticket Not Found"),
            TicketAlreadyClosedException => (HttpStatusCode.BadRequest, "Ticket Already Closed"),
            SpotAlreadyOccupiedException => (HttpStatusCode.Conflict, "Spot Already Occupied"),
            SpotAlreadyFreeException => (HttpStatusCode.BadRequest, "Spot Already Free"),
            _ => (HttpStatusCode.InternalServerError, "Internal Server Error")
        };

        context.Response.StatusCode = (int)statusCode;

        var problem = new
        {
            type = $"https://httpstatuses.com/{(int)statusCode}",
            title,
            status = (int)statusCode,
            detail = exception.Message,
            traceId = context.TraceIdentifier
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}
