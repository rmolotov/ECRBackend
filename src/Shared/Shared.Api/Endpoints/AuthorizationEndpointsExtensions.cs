using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace Shared.Api.Endpoints;

public static class AuthorizationEndpointsExtensions
{
    extension<TBuilder>(TBuilder builder) where TBuilder : IEndpointConventionBuilder
    {
        public TBuilder RequireBearerAuthorization() =>
            builder
                .RequireAuthorization(new AuthorizeAttribute
                {
                    AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme
                })
                .WithMetadata(
                    new ProducesResponseTypeMetadata(StatusCodes.Status401Unauthorized, typeof(void)),
                    new ProducesResponseTypeMetadata(StatusCodes.Status403Forbidden, typeof(void)));
    }
}
