using MediatR;

namespace PetsProject.Server.Commands.BookingCommands
{
    public class DeleteBookingCommand : IRequest<bool>
    {
        public long Id { get; set; }

        public DeleteBookingCommand(long id)
        {
            Id = id;
        }
    }
}
