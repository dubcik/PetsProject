using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.BookingQuery
{
    public class GetBookingByAnimalIdQuery : IRequest<BookingDto>
    {
        public long Id { get; set; }

        public GetBookingByAnimalIdQuery(long id)
        {
            Id = id;
        }

    }
}
