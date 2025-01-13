using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.HotelSpaceQuery
{
    public class GetHotelSpacesQuery : IRequest<IEnumerable<HotelSpaceDto>>
    {
    }
}
