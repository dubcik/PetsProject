using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class HotelsReadService : IHotelsReadService
    {
        private readonly IHotelRepository _hotelservice;

        public HotelsReadService(IHotelRepository hotelservice) : base()
        {
            _hotelservice = hotelservice;
        }
        public async Task<IEnumerable<HotelDto>> GetAllHotelsAsync()
        {
            return await _hotelservice.GetListAsync();
        }
        public async Task<HotelDto?> GetHotelByIdAsync(long id)
        {
            return await _hotelservice.GetAsync(id);
        }
    }
}
