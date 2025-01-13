using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.ClientQuery;
using PetsProject.Server.Query.UserQuery;

namespace PetsProject.Server.Handlers.User
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
    {
        private readonly IUsersReadService _usersReadService;

        public GetUserByIdQueryHandler(IUsersReadService usersReadService)
        {
            _usersReadService = usersReadService;
        }

        public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _usersReadService.GetUserByIdAsync(request.Id);
            return user == null ? null : user;
        }
    }
}