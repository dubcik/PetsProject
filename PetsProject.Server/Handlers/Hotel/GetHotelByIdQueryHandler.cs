using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.HotelQuery;

namespace PetsProject.Server.Handlers.Hotel
{
    public class GetHotelByIdQueryHandler : IRequestHandler<GetHotelByIdQuery, HotelDto?>
    {
        private readonly IHotelsReadService _hotelsReadService;

        public GetHotelByIdQueryHandler(IHotelsReadService hotelsReadService)
        {
            _hotelsReadService = hotelsReadService;
        }

        public async Task<HotelDto?> Handle(GetHotelByIdQuery request, CancellationToken cancellationToken)
        {
            var hotel = await _hotelsReadService.GetHotelByIdAsync(request.Id);
            return hotel == null ? null : hotel;
        }
    }
}