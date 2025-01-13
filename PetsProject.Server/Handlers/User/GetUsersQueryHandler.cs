using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.UserQuery;

namespace PetsProject.Server.Handlers.User
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQuery, IEnumerable<UserDto>>
    {
        private readonly IUsersReadService _usersReadService;

        public GetUsersQueryHandler(IUsersReadService usersReadService)
        {
            _usersReadService = usersReadService;
        }

        public async Task<IEnumerable<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
                return await _usersReadService.GetAllUsersAsync();
        }
    }
}