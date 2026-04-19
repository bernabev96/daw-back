using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace daw_back.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception processing {Method} {Path}", context.Request.Method, context.Request.Path);
                await HandleExceptionAsync(context, ex);
            }
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var statusCode = exception switch
            {
                ValidationException => StatusCodes.Status400BadRequest,
                ArgumentException => StatusCodes.Status400BadRequest,
                InvalidOperationException => StatusCodes.Status400BadRequest,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
                DbUpdateConcurrencyException => StatusCodes.Status409Conflict,
                DbUpdateException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };

            var response = new ErrorResponse
            {
                StatusCode = statusCode,
                Message = GetMessage(statusCode),
                Details = _environment.IsDevelopment() ? exception.Message : null,
                Path = context.Request.Path,
                TraceId = context.TraceIdentifier,
                Timestamp = DateTimeOffset.UtcNow
            };

            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            return context.Response.WriteAsync(json);
        }

        private static string GetMessage(int statusCode)
        {
            return statusCode switch
            {
                StatusCodes.Status400BadRequest => "La solicitud no es válida.",
                StatusCodes.Status401Unauthorized => "No autorizado.",
                StatusCodes.Status404NotFound => "El recurso solicitado no existe.",
                StatusCodes.Status409Conflict => "La operación no se puede completar por un conflicto de datos.",
                _ => "Se ha producido un error inesperado."
            };
        }

        private sealed class ErrorResponse
        {
            public int StatusCode { get; set; }
            public string Message { get; set; } = string.Empty;
            public string? Details { get; set; }
            public string? Path { get; set; }
            public string? TraceId { get; set; }
            public DateTimeOffset Timestamp { get; set; }
        }
    }
}
