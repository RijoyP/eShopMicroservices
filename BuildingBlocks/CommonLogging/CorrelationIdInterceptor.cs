using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.AspNetCore.Http;

namespace CommonLogging
{
    public class CorrelationIdInterceptor : Interceptor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CorrelationIdInterceptor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
            TRequest request,
            ClientInterceptorContext<TRequest, TResponse> context,
            AsyncUnaryCallContinuation<TRequest, TResponse> continuation)
        {
            var headers = new Metadata();
            var correlationIdHeader = "X-Correlation-ID";

            if (_httpContextAccessor.HttpContext?.Request.Headers.TryGetValue(correlationIdHeader, out var correlationId) == true)
            {
                headers.Add(correlationIdHeader, correlationId.ToString());
            }

            var newContext = new ClientInterceptorContext<TRequest, TResponse>(
                context.Method,
                context.Host,
                context.Options.WithHeaders(headers));

            return continuation(request, newContext);
        }
    }
}
