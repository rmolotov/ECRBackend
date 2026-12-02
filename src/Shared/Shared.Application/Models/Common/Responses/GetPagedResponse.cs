namespace Shared.Application.Models.Common.Responses;

public record GetPagedResponse<TResult>
{
    public int PageNumber { get; init; }
    public int PageSize { get; init; }

    public long TotalResults { get; init; }
    public long TotalPages { get; init; }

    public List<TResult> Results { get; init; } = [];
}
