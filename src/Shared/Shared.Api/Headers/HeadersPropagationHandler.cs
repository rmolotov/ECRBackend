namespace Shared.Api.Headers;

public class HeadersPropagationHandler(IHttpContextAccessor contextAccessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var headers = contextAccessor.HttpContext?.GetRequestHeaders();
        if (headers is not null)
        {
            if (!request.Headers.Contains(Constants.Headers.RequestId))
                request.Headers.TryAddWithoutValidation(Constants.Headers.RequestId, headers.RequestId.ToString());

            if (!request.Headers.Contains(Constants.Headers.ClientId))
                request.Headers.TryAddWithoutValidation(Constants.Headers.ClientId, headers.ClientId);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
