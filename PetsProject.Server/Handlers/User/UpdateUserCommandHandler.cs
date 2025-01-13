using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.UserCommands;

namespace PetsProject.Server.Handlers.User
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, bool>
    {
        private readonly IUsersWriteService _usersWriteService;

        public UpdateUserCommandHandler(IUsersWriteService usersWriteService)
        {
            _usersWriteService = usersWriteService;
        }

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            return await _usersWriteService.PutUsersAsync(request.UpdateUserDto);
        }
    }
}
