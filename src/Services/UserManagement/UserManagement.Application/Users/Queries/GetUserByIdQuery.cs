using MediatR;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public sealed record GetUserByIdQuery : IRequest<UserResponse>
{
    public Guid Id { get; init; }
}
