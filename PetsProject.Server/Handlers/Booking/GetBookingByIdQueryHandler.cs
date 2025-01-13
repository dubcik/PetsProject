using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.BookingQuery;

namespace PetsProject.Server.Handlers.Booking
{
    public class GetBookingByIdQueryHandler : IRequestHandler<GetBookingByIdQuery, BookingDto?>
    {
        private readonly IBookingsReadService _bookingsReadServices;

        public GetBookingByIdQueryHandler(IBookingsReadService bookingsReadServices)
        {
            _bookingsReadServices = bookingsReadServices;
        }

        public async Task<BookingDto?> Handle(GetBookingByIdQuery request, CancellationToken cancellationToken)
        {
            var booking = await _bookingsReadServices.GetBookingByIdAsync(request.Id);
            return booking == null ? null : booking;
        }
    }
}