using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class HotelSpacesWriteService : IHotelSpacesWriteService
    {
        private readonly IHotelSpaceRepository _hotelSpaceService;

        public HotelSpacesWriteService(IHotelSpaceRepository hotelSpaceService) : base()
        {
            _hotelSpaceService = hotelSpaceService;
        }

        public async Task<bool> PostHotelSpaceAsync(AddHotelSpaceDto addHotelSpaceDTO)
        {
            return await _hotelSpaceService.PostAsync(addHotelSpaceDTO);
        }
        public async Task<bool> PutHotelSpaceAsync(UpdateHotelSpaceDto updateHotelSpaceDTO)
        {
            return await _hotelSpaceService.UpdateAsync(updateHotelSpaceDTO);
        }
        public async Task<bool> DeleteHotelSpaceAsync(long id)
        {
            return await _hotelSpaceService.DeleteAsync(id);
        }
    }
}
