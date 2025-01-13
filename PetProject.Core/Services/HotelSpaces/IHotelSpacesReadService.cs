using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IHotelSpacesReadService
    {
        public Task<IEnumerable<HotelSpaceDto>> GetAllHotelSpacesAsync();
        public Task<HotelSpaceDto?> GetHotelSpaceByIdAsync(long id);
    }
}
