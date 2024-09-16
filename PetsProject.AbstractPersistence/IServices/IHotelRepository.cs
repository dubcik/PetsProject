using PetsProject.AbstractPersistence.Dto;

namespace PetsProject.AbstractPersistence.IServices
{
    public interface IHotelRepository
    {
        Task<HotelDto?> GetAsync(long id);

        Task<List<HotelDto>> GetListAsync();

        Task<bool> PostAsync(AddHotelDto entity);

        Task<bool> UpdateAsync(UpdateHotelDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
