using System.Diagnostics;

namespace _25_Miiddleware_Demo.Middleware
{
    // Middleware classes need a constructor that accepts RequestDelegate
    // and an Invoke or InvokeAsync method.
    public class RequestLoggerMiddleware
    {
        private readonly RequestDelegate _next; // Represents the next middleware in the pipeline
        private readonly ILogger<RequestLoggerMiddleware> _logger; // Dependency Injection!

        public RequestLoggerMiddleware(RequestDelegate next, ILogger<RequestLoggerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // This method is invoked by the framework for each request
        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            _logger.LogInformation($"Request received: {context.Request.Method} {context.Request.Path}");

            // Pass the request to the next middleware in the pipeline
            await _next(context);

            // This code runs AFTER the rest of the pipeline has executed
            sw.Stop();
            _logger.LogInformation($"Request finished: {context.Request.Method} {context.Request.Path} in {sw.ElapsedMilliseconds}ms. Status: {context.Response.StatusCode}");
        }
    }

    // Extension method to make adding our middleware easier in Program.cs
    public static class RequestLoggerMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestLogger(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestLoggerMiddleware>();
        }
    }
}
