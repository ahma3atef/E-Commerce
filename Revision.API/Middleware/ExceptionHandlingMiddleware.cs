using Revision.API.DTOs;
using Revision.API.Exceptions;
using System.Net;
using System.Text.Json;

namespace Revision.API.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(
            RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            // Map each custom exception type to the right HTTP status code
            var statusCode = ex switch
            {
                NotFoundException => HttpStatusCode.NotFound,        // 404
                ConflictException => HttpStatusCode.Conflict,        // 409
                UnauthorizedException => HttpStatusCode.Unauthorized,    // 401
                BadRequestException => HttpStatusCode.BadRequest,      // 400
                _ => HttpStatusCode.InternalServerError  // 500 — anything unexpected
            };

            // Log differently based on severity
            if (statusCode == HttpStatusCode.InternalServerError)
            {
                // Unexpected errors get full detail in the logs — something we need to fix
                _logger.LogError(ex, "Unhandled exception occurred");
            }
            else
            {
                // Expected errors (not found, conflict, etc.) are just informational
                _logger.LogWarning("{ExceptionType}: {Message}", ex.GetType().Name, ex.Message);
            }

            var response = new ErrorResponseDto
            {
                // Never leak internal exception details to the client for 500s
                Message = statusCode == HttpStatusCode.InternalServerError
                                ? "An unexpected error occurred. Please try again later."
                                : ex.Message,
                StatusCode = (int)statusCode
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
