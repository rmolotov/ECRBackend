using Microsoft.EntityFrameworkCore.Storage;
using UserManagement.Application.Interfaces;

namespace UserManagement.Persistence.Database;

public sealed class ApplicationTransactionAdapter(IDbContextTransaction transaction) : IApplicationTransaction
{
    public Task Commit(CancellationToken cancellationToken) =>
        transaction.CommitAsync(cancellationToken);

    public Task Rollback(CancellationToken cancellationToken) =>
        transaction.RollbackAsync(cancellationToken);

    public ValueTask DisposeAsync() =>
        transaction.DisposeAsync();

    public void Dispose() =>
        transaction.Dispose();
}
