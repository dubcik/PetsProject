

using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class HotelsWriteService : IHotelsWriteService
    {
        private readonly IHotelRepository _hotelService;

        public HotelsWriteService(IHotelRepository hotelService) : base()
        {
            _hotelService = hotelService;
        }

        public async Task<bool> PostHotelAsync(AddHotelDto addHotelDTO)
        {
            return await _hotelService.PostAsync(addHotelDTO);
        }
        public async Task<bool> PutHotelAsync(UpdateHotelDto updateHotelDTO)
        {
            return await _hotelService.UpdateAsync(updateHotelDTO);
        }
        public async Task<bool> DeleteHotelAsync(long id)
        {
            return await _hotelService.DeleteAsync(id);
        }
    }
}
