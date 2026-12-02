using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using UserManagement.Persistence.Database;

namespace UserManagement.Tests.Common;

// The in-memory database lives exactly as long as this connection stays open.
public sealed class SqliteDatabase : IDisposable
{
    public SqliteDatabase()
    {
        Connection = new SqliteConnection("DataSource=:memory:");
        Connection.Open();

        Options = new DbContextOptionsBuilder<UserManagementContext>()
            .UseSqlite(Connection)
            .Options;

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public SqliteConnection Connection { get; }
    public DbContextOptions<UserManagementContext> Options { get; }

    public UserManagementContext CreateContext() => new(Options);

    public void Dispose() => Connection.Dispose();
}
