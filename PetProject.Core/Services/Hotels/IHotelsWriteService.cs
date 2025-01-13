

using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IHotelsWriteService
    {
        public Task<bool> PostHotelAsync(AddHotelDto addHotelDTO);
        public Task<bool> PutHotelAsync(UpdateHotelDto updateHotelDTO);
        public Task<bool> DeleteHotelAsync(long id);
    }
}
