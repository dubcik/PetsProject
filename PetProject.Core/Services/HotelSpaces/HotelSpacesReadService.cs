using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class HotelSpacesReadService : IHotelSpacesReadService
    {
        private readonly IHotelSpaceRepository _hotelSpaceservice;

        public HotelSpacesReadService(IHotelSpaceRepository hotelSpaceservice) : base()
        {
            _hotelSpaceservice = hotelSpaceservice;
        }
        public async Task<IEnumerable<HotelSpaceDto>> GetAllHotelSpacesAsync()
        {
            return await _hotelSpaceservice.GetListAsync();
        }
        public async Task<HotelSpaceDto?> GetHotelSpaceByIdAsync(long id)
        {
            return await _hotelSpaceservice.GetAsync(id);
        }
    }
}
