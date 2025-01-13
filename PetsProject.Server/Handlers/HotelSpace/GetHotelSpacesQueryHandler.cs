using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.HotelSpaceQuery;

namespace PetsProject.Server.Handlers.HotelSpace
{
    public class GetHotelSpacesQueryHandler : IRequestHandler<GetHotelSpacesQuery, IEnumerable<HotelSpaceDto>>
    {
        private readonly IHotelSpacesReadService _hotelSpacesReadService;

        public GetHotelSpacesQueryHandler(IHotelSpacesReadService hotelSpacesReadService)
        {
            _hotelSpacesReadService = hotelSpacesReadService;
        }

        public async Task<IEnumerable<HotelSpaceDto>> Handle(GetHotelSpacesQuery request, CancellationToken cancellationToken)
        {
                return await _hotelSpacesReadService.GetAllHotelSpacesAsync();
        }
    }
}