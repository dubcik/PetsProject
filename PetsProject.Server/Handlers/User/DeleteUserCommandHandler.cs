using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.UserCommands;

namespace PetsProject.Server.Handlers.User
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, bool>
    {
        private readonly IUsersWriteService _usersWriteService;

        public DeleteUserCommandHandler(IUsersWriteService usersWriteService)
        {
            _usersWriteService = usersWriteService;
        }

        public async Task<bool> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            return await _usersWriteService.DeleteUsersAsync(request.Id);
        }
    }
}
