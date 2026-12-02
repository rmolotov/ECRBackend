using Microsoft.Extensions.Primitives;

namespace Shared.Api.Headers;

public class HeadersMiddleware(RequestDelegate next, ILogger<HeadersMiddleware> logger)
{
    private const string RequestIdScopeKey = "XRequestId";
    private const string ClientIdScopeKey = "XClientId";

    public async Task InvokeAsync(HttpContext context)
    {
        // Health checks and other diagnostics are not client requests: no ids, no log scope.
        if (context.Request.Path.StartsWithSegments(Constants.Endpoints.DiagnosticPrefix))
        {
            await next(context);
            return;
        }

        var headers = ResolveHeaders(context.Request);
        var requestId = headers.RequestId.ToString();

        // Normalized request id is written back to the request, so it is forwarded as is to other services.
        context.Request.Headers[Constants.Headers.RequestId] = requestId;
        context.SetRequestHeaders(headers);

        // Set on response start, so the value is not lost when response headers are cleared (error pages).
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[Constants.Headers.RequestId] = requestId;
            return Task.CompletedTask;
        });

        using (logger.BeginScope(new Dictionary<string, object>
               {
                   [RequestIdScopeKey] = headers.RequestId,
                   [ClientIdScopeKey] = headers.ClientId
               }))
        {
            await next(context);
        }
    }

    private static RequestHeaders ResolveHeaders(HttpRequest request)
    {
        var requestId = TryParseGuid(request.Headers[Constants.Headers.RequestId], out var parsedRequestId)
            ? parsedRequestId
            : Guid.NewGuid();

        var clientId = TryParseGuid(request.Headers[Constants.Headers.ClientId], out var parsedClientId)
            ? parsedClientId.ToString()
            : Constants.Headers.UnknownClientId;

        return new RequestHeaders(requestId, clientId);
    }

    private static bool TryParseGuid(StringValues values, out Guid result)
    {
        result = Guid.Empty;
        return values.Count == 1
               && Guid.TryParse(values[0], out result)
               && result != Guid.Empty;
    }
}
