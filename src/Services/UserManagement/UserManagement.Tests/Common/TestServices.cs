using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using UserManagement.Application.DI;
using UserManagement.Application.Interfaces;
using UserManagement.Persistence.Database;
using UserManagement.Persistence.Models;
using UserManagement.Persistence.Repositories;

namespace UserManagement.Tests.Common;

// Application + Identity + EF wired as in Program, but on top of a SQLite in-memory database.
public static class TestServices
{
    public static ServiceProvider Create(SqliteDatabase database, Action<IServiceCollection>? configure = null)
    {
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddDbContext<IUserManagementContext, UserManagementContext>(options =>
            options.UseSqlite(database.Connection));
        services
            .AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<Guid>>()
            .AddEntityFrameworkStores<UserManagementContext>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddApplication();

        configure?.Invoke(services);

        return services.BuildServiceProvider(validateScopes: true);
    }
}
