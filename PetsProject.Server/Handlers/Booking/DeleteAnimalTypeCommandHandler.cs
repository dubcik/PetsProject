using MediatR;
using PetsProject.Core.Services;
using PetsProject.Server.Commands.AnimalCommands;

namespace PetsProject.Server.Handlers.Booking
{
    public class DeleteAnimalTypeCommandHandler : IRequestHandler<DeleteAnimalCommand, bool>
    {
        private readonly IBookingsWriteService _bookingsWriteService;

        public DeleteAnimalTypeCommandHandler(IBookingsWriteService bookingsWriteService)
        {
            _bookingsWriteService = bookingsWriteService;
        }

        public async Task<bool> Handle(DeleteAnimalCommand request, CancellationToken cancellationToken)
        {
            return await _bookingsWriteService.DeleteBookingAsync(request.Id);
        }
    }
}
