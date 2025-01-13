using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.HotelSpaceQuery
{
    public class GetHotelSpaceByIdQuery : IRequest<HotelSpaceDto>
    {
        public long Id { get; set; }

        public GetHotelSpaceByIdQuery(long id)
        {
            Id = id;
        }
    }
}
