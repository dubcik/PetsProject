using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.BookingQuery;

namespace PetsProject.Server.Handlers.Booking
{
    public class GetBookingByAnimalIdQueryHandler : IRequestHandler<GetBookingByAnimalIdQuery, BookingDto?>
    {
        private readonly IBookingsReadService _bookingsReadServices;
        private readonly IAnimalsReadService _animalsReadService;

        public GetBookingByAnimalIdQueryHandler(IBookingsReadService bookingsReadServices, IAnimalsReadService animalsReadService)
        {
            _bookingsReadServices = bookingsReadServices;
            _animalsReadService = animalsReadService;
        }

        public async Task<BookingDto?> Handle(GetBookingByAnimalIdQuery request, CancellationToken cancellationToken)
        {
            var animal = await _animalsReadService.GetAnimalByIdAsync(request.Id);
            if (animal == null)
            {
                return null;
            }
            else
            {
                return await _bookingsReadServices.GetBookingByIdAsync(animal.ClientId);
            }
        }
    }
}