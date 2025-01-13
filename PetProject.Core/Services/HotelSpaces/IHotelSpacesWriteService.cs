using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IHotelSpacesWriteService
    {
        public Task<bool> PostHotelSpaceAsync(AddHotelSpaceDto addHotelSpaceDTO);
        public Task<bool> PutHotelSpaceAsync(UpdateHotelSpaceDto updateHotelSpaceDTO);
        public Task<bool> DeleteHotelSpaceAsync(long id);
    }
}
