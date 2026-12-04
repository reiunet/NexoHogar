using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var statusCode = exception switch
        {
            KeyNotFoundException => StatusCodes.Status404NotFound,
            InvalidOperationException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        var problemDetails = new ProblemDetails
        {   Type = "about:blank",
            Status = statusCode,
            Title = statusCode switch
            
            {
                404 => "Recurso no encontrado",
                400 => "Solicitud no válida",
                _ => "Error interno del servidor"
            },
            Detail = statusCode == 500
                ? "Se ha producido un error interno."
                : exception.Message,
            Instance = context.Request.Path
        };

       context.Response.StatusCode = statusCode;
context.Response.ContentType = "application/problem+json; charset=utf-8";

await System.Text.Json.JsonSerializer.SerializeAsync(
    context.Response.Body,
    problemDetails
);
    }
}