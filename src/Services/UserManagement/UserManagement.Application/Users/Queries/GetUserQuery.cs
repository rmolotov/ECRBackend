using MediatR;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public record GetUserQuery(string? UserName) : IRequest<UserResponse>
{
}