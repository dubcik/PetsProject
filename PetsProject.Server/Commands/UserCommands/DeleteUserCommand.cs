using MediatR;

namespace PetsProject.Server.Commands.UserCommands
{
    public class DeleteUserCommand : IRequest<bool>
    {
        public long Id { get; set; }

        public DeleteUserCommand(long id)
        {
            Id = id;
        }
    }
}
