using System.Text.Json;
using Ascenso.Application.Exceptions;
using Ascenso.Domain.Common;
using Ascenso.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Ascenso.Api.Middleware;

/// <summary>
/// Middleware global RFC 7807 (application/problem+json) conforme a docs/contracts/error-codes.md.
/// Separa estrictamente 400, 401, 403, 404, 409 (xmin y Postgres 23505), 422 y 500 seguro.
/// </summary>
public sealed class ProblemDetailsExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ProblemDetailsExceptionMiddleware> _logger;

    public ProblemDetailsExceptionMiddleware(
        RequestDelegate next,
        ILogger<ProblemDetailsExceptionMiddleware> logger)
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
        catch (Exception ex) when (context.Response.HasStarted)
        {
            _logger.LogWarning(ex, "La respuesta HTTP ya había iniciado; no se puede escribir ProblemDetails.");
            throw;
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;
        var instance = context.Request.Path.Value ?? "/";

        ProblemDetails problemDetails = exception switch
        {
            ValidationException validationEx => CreateValidationProblemDetails(validationEx, instance, traceId),

            // Solo errores HTTP explícitos del cliente. Un ArgumentException/JsonException genérico es un
            // defecto del servidor y debe terminar en 500 seguro, no enmascararse como 400.
            BadHttpRequestException badRequestEx => CreateProblemDetails(
                badRequestEx.StatusCode,
                "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                "Solicitud inválida",
                "La solicitud HTTP enviada no es válida.",
                ErrorCodes.ValidacionEntrada,
                instance,
                traceId),

            NotAuthenticatedException notAuthEx => CreateProblemDetails(
                StatusCodes.Status401Unauthorized,
                "https://tools.ietf.org/html/rfc9110#section-15.5.2",
                "No autenticado",
                notAuthEx.Message,
                notAuthEx.Code,
                instance,
                traceId),

            InvalidCredentialsException authEx => CreateProblemDetails(
                StatusCodes.Status401Unauthorized,
                "https://tools.ietf.org/html/rfc9110#section-15.5.2",
                "No autenticado",
                authEx.Message,
                authEx.Code,
                instance,
                traceId),

            ForbiddenException forbiddenEx => CreateProblemDetails(
                StatusCodes.Status403Forbidden,
                "https://tools.ietf.org/html/rfc9110#section-15.5.4",
                "Acceso denegado",
                forbiddenEx.Message,
                forbiddenEx.Code,
                instance,
                traceId),

            UnauthorizedAccessException => CreateProblemDetails(
                StatusCodes.Status403Forbidden,
                "https://tools.ietf.org/html/rfc9110#section-15.5.4",
                "Acceso denegado",
                "No tiene permisos suficientes para ejecutar esta operación.",
                ErrorCodes.AccesoDenegado,
                instance,
                traceId),

            NotFoundException notFoundEx => CreateProblemDetails(
                StatusCodes.Status404NotFound,
                "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                "Recurso no encontrado",
                notFoundEx.Message,
                notFoundEx.Code,
                instance,
                traceId),

            ConflictException conflictEx => CreateProblemDetails(
                StatusCodes.Status409Conflict,
                "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                "Conflicto de estado o unicidad",
                conflictEx.Message,
                conflictEx.Code,
                instance,
                traceId),

            DbUpdateConcurrencyException => CreateProblemDetails(
                StatusCodes.Status409Conflict,
                "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                "Conflicto de concurrencia",
                "El registro fue modificado concurrentemente por otra operación. Actualice los datos e intente nuevamente.",
                ErrorCodes.ConcurrenciaConflicto,
                instance,
                traceId),

            DbUpdateException dbUpdateEx when IsUniqueViolation(dbUpdateEx) => CreateProblemDetails(
                StatusCodes.Status409Conflict,
                "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                "Registro duplicado",
                "Ya existe un registro con los mismos datos únicos.",
                ErrorCodes.RegistroDuplicado,
                instance,
                traceId),

            DomainRuleViolationException ruleEx => CreateProblemDetails(
                StatusCodes.Status422UnprocessableEntity,
                "https://tools.ietf.org/html/rfc9110#section-15.5.21",
                "Regla de negocio incumplida",
                ruleEx.Message,
                ruleEx.Code,
                instance,
                traceId),

            DomainException domainEx => CreateProblemDetails(
                StatusCodes.Status422UnprocessableEntity,
                "https://tools.ietf.org/html/rfc9110#section-15.5.21",
                "Regla de negocio incumplida",
                domainEx.Message,
                domainEx.Code,
                instance,
                traceId),

            _ => CreateInternalServerError(exception, instance, traceId)
        };

        // Response.Clear() elimina todas las cabeceras; se preservan las de CORS (y Vary) que el middleware
        // UseCors ya añadió, para que el navegador pueda leer el ProblemDetails desde otro origen.
        var preservedHeaders = context.Response.Headers
            .Where(h => h.Key.StartsWith("Access-Control-", StringComparison.OrdinalIgnoreCase) ||
                        h.Key.Equals("Vary", StringComparison.OrdinalIgnoreCase))
            .Select(h => new KeyValuePair<string, Microsoft.Extensions.Primitives.StringValues>(h.Key, h.Value))
            .ToList();

        context.Response.Clear();
        foreach (var header in preservedHeaders)
        {
            context.Response.Headers[header.Key] = header.Value;
        }

        context.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var payload = problemDetails is ValidationProblemDetails validationProblem
            ? JsonSerializer.Serialize(validationProblem, JsonOptions)
            : JsonSerializer.Serialize(problemDetails, JsonOptions);

        await context.Response.WriteAsync(payload);
    }

    private ProblemDetails CreateInternalServerError(Exception exception, string instance, string traceId)
    {
        // Registrar el detalle técnico únicamente en logs del servidor; jamás exponerlo en HTTP (CP-I-07).
        _logger.LogError(
            exception,
            "Error interno no controlado al procesar {Instance} (TraceId={TraceId}).",
            instance,
            traceId);

        return CreateProblemDetails(
            StatusCodes.Status500InternalServerError,
            "https://tools.ietf.org/html/rfc9110#section-15.6.1",
            "Error interno del servidor",
            "Ocurrió un error inesperado al procesar la solicitud.",
            ErrorCodes.ErrorInterno,
            instance,
            traceId);
    }

    private static ValidationProblemDetails CreateValidationProblemDetails(
        ValidationException validationEx,
        string instance,
        string traceId)
    {
        var errors = validationEx.Errors
            .GroupBy(e => ToCamelCase(e.PropertyName))
            .ToDictionary(
                g => string.IsNullOrEmpty(g.Key) ? "general" : g.Key,
                g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            Title = "Error de validación",
            Status = StatusCodes.Status400BadRequest,
            Detail = "Los datos enviados contienen errores de validación.",
            Instance = instance
        };

        problem.Extensions["code"] = ErrorCodes.ValidacionEntrada;
        problem.Extensions["traceId"] = traceId;
        return problem;
    }

    public static ProblemDetails CreateProblemDetails(
        int status,
        string type,
        string title,
        string detail,
        string code,
        string instance,
        string traceId)
    {
        var problem = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = status,
            Detail = detail,
            Instance = instance
        };

        problem.Extensions["code"] = code;
        problem.Extensions["traceId"] = traceId;
        return problem;
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        Exception? current = ex.InnerException;
        while (current is not null)
        {
            if (current is PostgresException pgEx && pgEx.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return true;
            }

            current = current.InnerException;
        }

        return false;
    }

    private static string ToCamelCase(string propertyName)
    {
        if (string.IsNullOrWhiteSpace(propertyName))
        {
            return string.Empty;
        }

        return string.Join(
            '.',
            propertyName.Split('.').Select(segment =>
                segment.Length == 0
                    ? segment
                    : char.ToLowerInvariant(segment[0]) + segment[1..]));
    }
}
