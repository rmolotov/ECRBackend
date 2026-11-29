using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Logging;
using Serilog;
using Shared.Api.Authentication;
using Shared.Api.Endpoints;
using Shared.Api.Services.CurrentUserService;
using UserManagement.Api.ExceptionHandling;
using UserManagement.Application.DI;
using UserManagement.Persistence.Database;
using UserManagement.Persistence.DI;
using UserManagement.Persistence.Identity;

using static Shared.Api.Constants.Authentication;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services
        .AddApplication()
        .AddPersistence(builder.Configuration);

    builder.Services
        .AddIdentity<ApplicationUser, IdentityRole<Guid>>()
        .AddEntityFrameworkStores<UserManagementContext>()
        .AddDefaultTokenProviders();

    // Auth
    var identitySettings = builder.Configuration.GetIdentitySettings();
    builder.Services.AddCustomAuthentication(identitySettings);

    builder.Services
        .AddAuthorizationBuilder()
        .AddPolicy(AuthorizationPolicies.ApiScopePolicy, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("scope", AuthorizationPolicies.ApiScope);
        })
        .AddPolicy(AuthorizationPolicies.UserScopePolicy, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("scope", AuthorizationPolicies.UserScope);
        });

    builder.Services
        .AddEndpointsApiExplorer()
        .AddSwaggerGen()
        .AddControllers();

    builder.Services
        .AddHttpContextAccessor()
        .AddScoped<ICurrentUserService, CurrentUserService>();

    builder.Services
        .AddProblemDetails()
        .AddExceptionHandler<ApplicationExceptionHandler>();

    builder.Services.AddHealthChecks();

    var app = builder.Build();

    app.Services.ApplyMigrations();

    app.UseExceptionHandler();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();

        IdentityModelEventSource.ShowPII = true;
    }

    app
        .UseRouting()
        .UseAuthentication()
        .UseAuthorization();

    app.MapControllers();
    app.UseDiagnosticEndpoints();

    app.Run();
}
catch (Exception exception)
{
    Log.Error(exception.Message);
    throw;
}
finally
{
    await Log.CloseAndFlushAsync();
}
