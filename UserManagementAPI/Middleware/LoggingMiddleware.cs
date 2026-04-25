using System.Diagnostics;

namespace UserManagementAPI.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString();

            // Log request
            _logger.LogInformation("Request {RequestId} started: {Method} {Path} from {RemoteIpAddress}", 
                requestId, context.Request.Method, context.Request.Path, context.Connection.RemoteIpAddress);

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Request {RequestId} failed with exception", requestId);
                throw;
            }
            finally
            {
                stopwatch.Stop();
                _logger.LogInformation("Request {RequestId} completed: {StatusCode} in {ElapsedMilliseconds}ms", 
                    requestId, context.Response.StatusCode, stopwatch.ElapsedMilliseconds);
            }
        }
    }
}
