using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.BookingCommands
{
    public class AddBookingCommand : IRequest<bool>
    {
        public AddBookingDto BookingDto { get; set; }

        public AddBookingCommand(AddBookingDto bookingDto)
        {
            BookingDto = bookingDto;
        }
    }
}
