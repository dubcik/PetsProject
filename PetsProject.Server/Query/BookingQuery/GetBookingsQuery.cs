using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.BookingQuery
{
    public class GetBookingsQuery : IRequest<IEnumerable<BookingDto>>
    {
    }
}
