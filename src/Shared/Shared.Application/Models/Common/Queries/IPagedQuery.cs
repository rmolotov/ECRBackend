namespace Shared.Application.Models.Common.Queries;

public interface IPagedQuery
{
    int PageNumber { get; }
    int PageSize { get; }
}
