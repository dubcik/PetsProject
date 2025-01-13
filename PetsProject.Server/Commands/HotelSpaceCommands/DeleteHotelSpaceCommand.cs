using MediatR;

namespace PetsProject.Server.Commands.HotelSpaceCommands
{
    public class DeleteHotelSpaceCommand : IRequest<bool>
    {
        public long Id { get; set; }

        public DeleteHotelSpaceCommand(long id)
        {
            Id = id;
        }
    }
}
