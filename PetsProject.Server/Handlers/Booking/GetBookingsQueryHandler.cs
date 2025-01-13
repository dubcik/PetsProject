using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.BookingQuery;

namespace PetsProject.Server.Handlers.Booking
{
    public class GetBookingsQueryHandler : IRequestHandler<GetBookingsQuery, IEnumerable<BookingDto>>
    {
        private readonly IBookingsReadService _bookingsReadServices;

        public GetBookingsQueryHandler(IBookingsReadService bookingsReadServices)
        {
            _bookingsReadServices = bookingsReadServices;
        }

        public async Task<IEnumerable<BookingDto>> Handle(GetBookingsQuery request, CancellationToken cancellationToken)
        {
            return await _bookingsReadServices.GetAllBookingAsync();
        }
    }
}