using MediatR;
using Vivu.Application.Common;
using Vivu.Application.DTOs.Responses.Users;
using Vivu.Domain.Shared;

namespace Vivu.Application.UseCases.Users.Queries.GetAllUsers
{
    public class GetAllUsersQuery : IRequest<Result<List<UserDto>>>
    {
    }
}

