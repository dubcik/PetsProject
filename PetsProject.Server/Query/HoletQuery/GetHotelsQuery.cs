using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.HotelQuery
{
    public class GetHotelsQuery : IRequest<IEnumerable<HotelDto>>
    {
    }
}
