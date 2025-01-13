using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.BookingQuery
{
    public class GetBookingByIdQuery : IRequest<BookingDto>
    {
        public long Id { get; set; }

        public GetBookingByIdQuery(long id)
        {
            Id = id;
        }
    }
}
