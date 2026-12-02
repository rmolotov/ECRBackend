namespace Shared.Api.Headers;

public sealed record RequestHeaders(Guid RequestId, string ClientId);

public static class RequestHeadersExtensions
{
    private static readonly object ItemsKey = new();

    extension(HttpContext context)
    {
        // Returns null if HeadersMiddleware is not registered in the pipeline
        public RequestHeaders? GetRequestHeaders()
        {
            return context.Items.TryGetValue(ItemsKey, out var value)
                ? value as RequestHeaders
                : null;
        }

        internal void SetRequestHeaders(RequestHeaders headers)
        {
            context.Items[ItemsKey] = headers;
        }
    }
}
