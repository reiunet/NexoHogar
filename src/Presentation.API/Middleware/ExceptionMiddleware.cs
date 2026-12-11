using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Core.Domain.Exceptions;

namespace Presentation.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Recurso no encontrado.");
            await HandleExceptionAsync(context, HttpStatusCode.NotFound, "Recurso No Encontrado", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Operación inválida.");
            await HandleExceptionAsync(context, HttpStatusCode.BadRequest, "Solicitud Inválida", ex.Message);
        }
        catch (ContratoVencidoException ex)
        {
            _logger.LogWarning(ex, "Contrato vencido.");
            await HandleExceptionAsync(context, HttpStatusCode.Conflict, "Contrato Vencido", ex.Message);
        }
        catch (TecnicoOcupadoException ex)
        {
            _logger.LogWarning(ex, "Técnico ocupado.");
            await HandleExceptionAsync(context, HttpStatusCode.Conflict, "Técnico Ocupado", ex.Message);
        }
        catch (StockInsuficienteException ex)
        {
            _logger.LogWarning(ex, "Stock insuficiente.");
            await HandleExceptionAsync(context, HttpStatusCode.BadRequest, "Stock Insuficiente", ex.Message);
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning(ex, "Conflicto de estado.");
            await HandleExceptionAsync(context, HttpStatusCode.Conflict, "Conflicto de Estado", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error crítico interno no controlado.");
            await HandleExceptionAsync(context, HttpStatusCode.InternalServerError, "Error Interno del Servidor", "Ocurrió un error inesperado.");
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, HttpStatusCode statusCode, string title, string detail)
    {
        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        // Estandarización RFC 7807 con traceId y Type
        var problemDetails = new ProblemDetails
        {
            Type = $"https://httpstatuses.com/{(int)statusCode}",
            Title = title,
            Status = (int)statusCode,
            Detail = detail,
            Instance = context.Request.Path
        };
        
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        var json = JsonSerializer.Serialize(problemDetails);
        await context.Response.WriteAsync(json);
    }
}