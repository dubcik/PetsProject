using PetsProject.AbstractPersistence.Dto;
using PetsProject.Persistence.Models;

namespace PetsProject.AbstractPersistence.IServices
{
    public interface IHotelSpaceRepository
    {
        Task<HotelSpaceDto?> GetAsync(long id);

        Task<List<HotelSpaceDto>> GetListAsync();

        Task<bool> PostAsync(AddHotelSpaceDto entity);

        Task<bool> UpdateAsync(UpdateHotelSpaceDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
