using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.UserCommands;

namespace PetsProject.Server.Handlers.User
{
    public class AddUserCommandHandler : IRequestHandler<AddUserCommand, bool>
    {
        private readonly IUsersWriteService _usersWriteService;

        public AddUserCommandHandler(IUsersWriteService usersWriteService)
        {
            _usersWriteService = usersWriteService;
        }

        public async Task<bool> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
            return await _usersWriteService.PostUsersAsync(request.UserDto);
        }
    }
}
