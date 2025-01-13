using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.UserQuery
{
    public class GetUsersQuery : IRequest<IEnumerable<UserDto>>
    {
    }
}
