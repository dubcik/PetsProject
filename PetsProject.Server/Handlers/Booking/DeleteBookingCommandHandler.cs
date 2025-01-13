using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.BookingCommands;

namespace PetsProject.Server.Handlers.Booking
{
    public class DeleteBookingCommandHandler : IRequestHandler<DeleteBookingCommand, bool>
    {
        private readonly IBookingsWriteService _bookingsWriteService;

        public DeleteBookingCommandHandler(IBookingsWriteService bookingsWriteService)
        {
            _bookingsWriteService = bookingsWriteService;
        }

        public async Task<bool> Handle(DeleteBookingCommand request, CancellationToken cancellationToken)
        {
            return await _bookingsWriteService.DeleteBookingAsync(request.Id);
        }
    }
}
