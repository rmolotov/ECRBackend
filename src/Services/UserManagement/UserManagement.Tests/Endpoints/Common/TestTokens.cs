using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

using static Shared.Api.Constants.Authentication;

namespace UserManagement.Tests.Endpoints.Common;

// Real JWTs signed with a test key: the JwtBearer handler, claim mapping (sub -> NameIdentifier) and
// the scope policies of Program run unchanged.
public static class TestTokens
{
    private const string Issuer = "https://identity.tests";
    private const string Audience = "https://user-management.tests";

    private static readonly SymmetricSecurityKey SigningKey =
        new(Encoding.UTF8.GetBytes("user-management-tests-signing-key-0123456789"));

    private static readonly SymmetricSecurityKey ForeignKey =
        new(Encoding.UTF8.GetBytes("some-other-issuer-signing-key-9876543210abcd"));

    public static TokenValidationParameters ValidationParameters => new()
    {
        ValidIssuer = Issuer,
        ValidAudience = Audience,
        IssuerSigningKey = SigningKey,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };

    public static string Player(Guid userId) => Create(userId, [AuthorizationPolicies.UserScope]);

    public static string Service() => Create(null, [AuthorizationPolicies.ApiScope]);

    public static string Create(
        Guid? userId,
        IEnumerable<string> scopes,
        DateTime? expires = null,
        bool foreignSignature = false)
    {
        var claims = scopes.Select(scope => new Claim("scope", scope)).ToList();
        if (userId is not null)
            claims.Add(new Claim("sub", userId.Value.ToString()));

        var expiresAt = expires ?? DateTime.UtcNow.AddMinutes(5);

        return new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = Issuer,
            Audience = Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = expiresAt.AddMinutes(-10),
            IssuedAt = expiresAt.AddMinutes(-10),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(
                foreignSignature ? ForeignKey : SigningKey,
                SecurityAlgorithms.HmacSha256)
        });
    }
}
