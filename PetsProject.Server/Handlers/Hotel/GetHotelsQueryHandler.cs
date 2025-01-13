using MediatR;
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Core.Services;
using PetsProject.Server.Query.HotelQuery;

namespace PetsProject.Server.Handlers.Hotel
{
    public class GetHotelsQueryHandler : IRequestHandler<GetHotelsQuery, IEnumerable<HotelDto>>
    {
        private readonly IHotelsReadService _hotelsReadService;

        public GetHotelsQueryHandler(IHotelsReadService hotelsReadService)
        {
            _hotelsReadService = hotelsReadService;
        }

        public async Task<IEnumerable<HotelDto>> Handle(GetHotelsQuery request, CancellationToken cancellationToken)
        {
                return await _hotelsReadService.GetAllHotelsAsync();
        }
    }
}