using MediatR;

namespace PetsProject.Server.Commands.ClientCommands
{
    public class DeleteClientCommand : IRequest<bool>
    {
        public long Id { get; set; }

        public DeleteClientCommand(long id)
        {
            Id = id;
        }
    }
}
