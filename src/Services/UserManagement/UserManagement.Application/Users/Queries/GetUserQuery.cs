using MediatR;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public sealed record GetUserQuery : IRequest<UserResponse>
{
    public string? UserName { get; init; }
}
