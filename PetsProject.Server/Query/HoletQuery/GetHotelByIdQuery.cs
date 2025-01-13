using MediatR;
using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Server.Query.HotelQuery
{
    public class GetHotelByIdQuery : IRequest<HotelDto>
    {
        public long Id { get; set; }

        public GetHotelByIdQuery(long id)
        {
            Id = id;
        }
    }
}
