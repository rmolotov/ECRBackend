namespace UserManagement.Application.Interfaces;

public interface IApplicationTransaction : IAsyncDisposable, IDisposable
{
    Task Commit(CancellationToken cancellationToken = default);

    Task Rollback(CancellationToken cancellationToken = default);
}
