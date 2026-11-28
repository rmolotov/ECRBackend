using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Application.Interfaces;
using UserManagement.Persistence.Database;

namespace UserManagement.Persistence.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("UsersConnection");

        // Also registers UserManagementContext itself, resolving to the same scoped instance
        // (Identity stores and IUserManagementContext share one context and transaction).
        return services
            .AddDbContext<IUserManagementContext, UserManagementContext>(options => options
                .UseNpgsql(connectionString));
    }

    public static void ApplyMigrations(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<UserManagementContext>();

        if (context.Database.GetPendingMigrations().Any())
            context.Database.Migrate();
    }
}
