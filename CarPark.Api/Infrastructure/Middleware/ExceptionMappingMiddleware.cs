/*
 * ExceptionMappingMiddleware.cs
 * -----------------------------
 * Middleware centralizes exception handling and converts exceptions into proper HTTP responses.
 *
 * Why use middleware? If we had try/catch blocks in controllers, we'd repeat logic. Middleware keeps controllers clean.
 */
using System.Net;
using System.Text.Json;
using CarPark.Api.Infrastructure.Errors;

namespace CarPark.Api.Infrastructure.Middleware
{
    public class ExceptionMappingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMappingMiddleware> _logger;

        public ExceptionMappingMiddleware(RequestDelegate next, ILogger<ExceptionMappingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (DomainException dex)
            {
                _logger.LogWarning(dex, "Domain error");
                context.Response.StatusCode = dex.StatusCode;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = dex.Message }));
            }
            catch (ArgumentException aex)
            {
                _logger.LogWarning(aex, "Validation error");
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = aex.Message }));
            }
            catch (InvalidOperationException ioex)
            {
                _logger.LogWarning(ioex, "Conflict/state error");
                context.Response.StatusCode = (int)HttpStatusCode.Conflict;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = ioex.Message }));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled error");
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";
                await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = "An unexpected error occurred." }));
            }
        }
    }

    // Extension method to make the middleware easy to register
    public static class ExceptionMappingExtensions
    {
        public static IApplicationBuilder UseDomainExceptionMapping(this IApplicationBuilder app)
            => app.UseMiddleware<ExceptionMappingMiddleware>();
    }
}
