using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.BookingCommands;

namespace PetsProject.Server.Handlers.Booking
{
    public class AddBookingCommandHandler : IRequestHandler<AddBookingCommand, bool>
    {
        private readonly IBookingsWriteService _bookingsWriteService;

        public AddBookingCommandHandler(IBookingsWriteService bookingsWriteService)
        {
            _bookingsWriteService = bookingsWriteService;
        }

        public async Task<bool> Handle(AddBookingCommand request, CancellationToken cancellationToken)
        {
            return await _bookingsWriteService.PostBookingAsync(request.BookingDto);
        }
    }
}
