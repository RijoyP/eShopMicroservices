using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CommonLogging
{
    public class CorrelationIdMiddleware
    {
        private const string CorrelationHeader = "X-Correlation-ID";
        private readonly RequestDelegate _next;

        public CorrelationIdMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // If incoming request has correlation id, use it; else generate one
            if (!context.Request.Headers.TryGetValue(CorrelationHeader, out var correlationId))
            {
                correlationId = Guid.NewGuid().ToString();
                context.Request.Headers[CorrelationHeader] = correlationId;
            }

            // Add correlation id to response
            context.Response.Headers[CorrelationHeader] = correlationId;

            // Make it available for logs and telemetry
            var logger = context.RequestServices.GetRequiredService<ILoggerFactory>()
                .CreateLogger("Correlation");
            logger.LogInformation("Handling request with Correlation ID: {CorrelationId}", correlationId);

            await _next(context);
        }
    }

}
