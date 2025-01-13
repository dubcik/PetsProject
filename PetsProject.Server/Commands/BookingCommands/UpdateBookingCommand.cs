using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Commands.BookingCommands
{
    public class UpdateBookingCommand : IRequest<bool>
    {
        public UpdateBookingDto UpdateBookingDto { get; set; }

        public UpdateBookingCommand(UpdateBookingDto updateBookingDto)
        {
            UpdateBookingDto = updateBookingDto;
        }
    }
}
