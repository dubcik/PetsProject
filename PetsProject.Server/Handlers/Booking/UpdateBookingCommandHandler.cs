using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.BookingCommandCommands;

namespace PetsProject.Server.Handlers.Booking
{
    public class UpdateBookingCommandHandler : IRequestHandler<UpdateBookingCommand, bool>
    {
        private readonly IBookingsWriteService _bookingsWriteService;

        public UpdateBookingCommandHandler(IBookingsWriteService bookingsWriteService)
        {
            _bookingsWriteService = bookingsWriteService;
        }

        public async Task<bool> Handle(UpdateBookingCommand request, CancellationToken cancellationToken)
        {
            return await _bookingsWriteService.PutBookingAsync(request.UpdateBookingDto);
        }
    }
}
