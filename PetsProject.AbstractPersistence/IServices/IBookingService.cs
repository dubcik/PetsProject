using PetsProject.AbstractPersistence.Dto;

namespace PetsProject.AbstractPersistence.IServices
{
    public interface IBookingService
    {
        Task<BookingDto?> GetAsync(long id);

        Task<List<BookingDto>> GetListAsync();

        Task<bool> PostAsync(AddBookingDto entity);

        Task<bool> UpdateAsync(UpdateBookingDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
