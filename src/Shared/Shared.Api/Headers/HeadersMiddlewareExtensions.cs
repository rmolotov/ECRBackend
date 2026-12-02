namespace Shared.Api.Headers;

public static class HeadersMiddlewareExtensions
{
    extension(IApplicationBuilder app)
    {
        // Should be placed as early as possible in the pipeline
        public IApplicationBuilder UseHeadersMiddleware()
        {
            return app.UseMiddleware<HeadersMiddleware>();
        }
    }

    extension(IHttpClientBuilder builder)
    {
        public IHttpClientBuilder AddHeadersPropagation()
        {
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<HeadersPropagationHandler>();

            return builder.AddHttpMessageHandler<HeadersPropagationHandler>();
        }
    }
}
