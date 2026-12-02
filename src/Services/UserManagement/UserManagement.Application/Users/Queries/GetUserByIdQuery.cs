using MediatR;
using UserManagement.Application.Users.Responses;

namespace UserManagement.Application.Users.Queries;

public record GetUserByIdQuery(Guid Id) : IRequest<UserResponse>
{
}