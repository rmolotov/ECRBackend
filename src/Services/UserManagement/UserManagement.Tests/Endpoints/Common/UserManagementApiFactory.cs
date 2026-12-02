using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using UserManagement.Application.Interfaces;
using UserManagement.Persistence.Database;

namespace UserManagement.Tests.Endpoints.Common;

// Runs the real Program with: SQLite in-memory instead of PostgreSQL, test-signed JWTs instead of
// IdentityServer metadata and a substituted ISender (unless ReplaceSender is false).
public class UserManagementApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection connection = new("DataSource=:memory:");

    public UserManagementApiFactory()
    {
        connection.Open();
        PrepareDatabase();
    }

    public ISender Sender { get; } = Substitute.For<ISender>();

    protected virtual bool ReplaceSender => true;

    public HttpClient CreateClient(string? token)
    {
        var client = CreateClient();
        if (token is not null)
            client.DefaultRequestHeaders.Authorization = new("Bearer", token);

        return client;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Development: appsettings.Development.json supplies the IdentitySettings section Program requires.
        builder.UseEnvironment("Development");

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<UserManagementContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<UserManagementContext>>();
            services.AddDbContext<IUserManagementContext, UserManagementContext>(options => options.UseSqlite(connection));

            if (ReplaceSender)
            {
                services.RemoveAll<ISender>();
                services.AddSingleton(Sender);
            }

            // Registered after AddJwtBearer's own post-configure, so the metadata manager it built is dropped.
            services.PostConfigure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.Authority = null;
                options.ConfigurationManager = null;
                options.TokenValidationParameters = TestTokens.ValidationParameters;
            });
        });
    }

    // Program applies pending migrations on startup (ApplyMigrations). The Npgsql migrations cannot run on SQLite,
    // so the schema comes from the model and every migration is recorded as already applied.
    private void PrepareDatabase()
    {
        using var context = new UserManagementContext(
            new DbContextOptionsBuilder<UserManagementContext>().UseSqlite(connection).Options);

        context.Database.EnsureCreated();

        var history = context.GetService<IHistoryRepository>();
        context.Database.ExecuteSqlRaw(history.GetCreateScript());
        foreach (var migration in context.Database.GetMigrations())
            context.Database.ExecuteSqlRaw(history.GetInsertScript(new HistoryRow(migration, "tests")));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            connection.Dispose();
    }
}

public class RealPipelineApiFactory : UserManagementApiFactory
{
    protected override bool ReplaceSender => false;
}
