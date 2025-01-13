using MediatR;

namespace PetsProject.Server.Commands.HotelCommands
{
    public class DeleteHotelCommand : IRequest<bool>
    {
        public long Id { get; set; }

        public DeleteHotelCommand(long id)
        {
            Id = id;
        }
    }
}
