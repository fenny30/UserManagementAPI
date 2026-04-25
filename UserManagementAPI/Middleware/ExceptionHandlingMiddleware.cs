using System.Net;
using System.Text.Json;

namespace UserManagementAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.Clear();
            context.Response.ContentType = "application/json";

            var response = exception switch
            {
                ArgumentException => CreateErrorResponse(context, HttpStatusCode.BadRequest, "Invalid input provided", exception.Message),
                InvalidOperationException => CreateErrorResponse(context, HttpStatusCode.BadRequest, "Operation not allowed", exception.Message),
                KeyNotFoundException => CreateErrorResponse(context, HttpStatusCode.NotFound, "Resource not found", exception.Message),
                UnauthorizedAccessException => CreateErrorResponse(context, HttpStatusCode.Unauthorized, "Unauthorized access", exception.Message),
                _ => CreateErrorResponse(context, HttpStatusCode.InternalServerError, "An internal server error occurred", "Please try again later.")
            };

            var jsonResponse = JsonSerializer.Serialize(response);
            await context.Response.WriteAsync(jsonResponse);
        }

        private static object CreateErrorResponse(HttpContext context, HttpStatusCode statusCode, string message, string details)
        {
            context.Response.StatusCode = (int)statusCode;

            return new
            {
                error = new
                {
                    status = (int)statusCode,
                    message = message,
                    details = details,
                    timestamp = DateTime.UtcNow,
                    path = context.Request.Path,
                    requestId = context.TraceIdentifier
                }
            };
        }
    }
}
