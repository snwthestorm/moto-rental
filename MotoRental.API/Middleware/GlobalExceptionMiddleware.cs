using System.Net;
using System.Text.Json;
using MotoRental.Application.DTOs;
using MotoRental.Domain.Exceptions;

namespace MotoRental.API.Middleware;

public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            NotFoundException ex => (HttpStatusCode.NotFound, ex.Message),
            DuplicateException ex => (HttpStatusCode.BadRequest, ex.Message),
            BusinessRuleException ex => (HttpStatusCode.BadRequest, ex.Message),
            FormatException or ArgumentException => (HttpStatusCode.BadRequest, "Dados inválidos"),
            _ => (HttpStatusCode.InternalServerError, "Internal server error")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new MessageResponse { Message = message };
        var json = JsonSerializer.Serialize(response);

        await context.Response.WriteAsync(json);
    }
}
