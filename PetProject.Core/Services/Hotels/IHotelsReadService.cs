using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IHotelsReadService
    {
        public Task<IEnumerable<HotelDto>> GetAllHotelsAsync();
        public Task<HotelDto?> GetHotelByIdAsync(long id);
    }
}
