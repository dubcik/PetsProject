using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.HotelSpaceQuery;

namespace PetsProject.Server.Handlers.HotelSpace
{
    public class GetHotelSpaceByIdQueryHandler : IRequestHandler<GetHotelSpaceByIdQuery, HotelSpaceDto?>
    {
        private readonly IHotelSpacesReadService _hotelSpacesReadService;

        public GetHotelSpaceByIdQueryHandler(IHotelSpacesReadService HotelSpacesReadService)
        {
            _hotelSpacesReadService = HotelSpacesReadService;
        }

        public async Task<HotelSpaceDto?> Handle(GetHotelSpaceByIdQuery request, CancellationToken cancellationToken)
        {
            var hotelSpace = await _hotelSpacesReadService.GetHotelSpaceByIdAsync(request.Id);
            return hotelSpace == null ? null : hotelSpace;
        }
    }
}