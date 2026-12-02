using Asp.Versioning;
using Microsoft.Extensions.Options;
using RemoteConfig.Api;
using RemoteConfig.Api.Services;
using RemoteConfig.Application.Common.Mappings;
using RemoteConfig.Application.DI;
using RemoteConfig.Application.Interfaces;
using RemoteConfig.Persistence.Caching.Providers;
using RemoteConfig.Persistence.DI;
using Serilog;
using Shared.Api.Authentication;
using Shared.Api.Endpoints;
using Shared.Api.Headers;
using Swashbuckle.AspNetCore.SwaggerGen;

using static Shared.Api.Constants.Authentication;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

// Application
    builder.Services
        .AddAutoMapper(profile =>
        {
            profile.AddProfile(new HeroMappingProfile());
            profile.AddProfile(new EnemyMappingProfile());
            profile.AddProfile(new InventoryItemMappingProfile());
            profile.AddProfile(new StageMappingProfile());
        })
        .AddApplication()
        .AddPersistence(builder.Configuration)
        .AddCaching(config =>
        {
            config.AddProvider<MemoryCacheProvider>();
            config.AddProvider<RedisCacheProvider>();
        })
        .AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyHeader();
                policy.AllowAnyMethod();
                policy.AllowAnyOrigin();
            });
        })
        .AddControllers();

//Versioning and Swagger
    builder.Services
        .AddApiVersioning(options =>
        {
            options.ReportApiVersions = true;
            options.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
        .AddMvc()
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });
    builder.Services
        .AddTransient<IConfigureOptions<SwaggerGenOptions>, SwaggerConfigureOptions>()
        .AddSwaggerGen();

// Auth
    var identitySettings = builder.Configuration.GetIdentitySettings();
    builder.Services.AddCustomAuthentication(identitySettings);

    builder.Services
        .AddAuthorizationBuilder()
        .AddPolicy(AuthorizationPolicies.ApiScope, policy =>
        {
            policy.RequireAuthenticatedUser();
            policy.RequireClaim("scope", AuthorizationPolicies.ApiScope);
        });

// Custom services
    builder.Services
        .AddSingleton<ICurrentUserService, CurrentUserService>()
        .AddHttpContextAccessor();

    builder.Services
        .AddHealthChecks();

    var app = builder.Build();

    app
        .UseHeadersMiddleware()
        .UseSwagger()
        .UseSwaggerUI(config =>
        {
            config.RoutePrefix = string.Empty;
            foreach (var description in app.DescribeApiVersions())
                config.SwaggerEndpoint(
                    $"swagger/{description.GroupName}/swagger.json",
                    $"{description.ApiVersion}"
                );
        })
        .UseRouting()
        .UseHttpsRedirection()
        .UseCors("AllowAll")
        .UseAuthentication()
        .UseAuthorization();

    app
        .MapControllers();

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