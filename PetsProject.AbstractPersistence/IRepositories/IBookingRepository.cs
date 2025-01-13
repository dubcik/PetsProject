using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.AbstractPersistence.IRepositories
{
    public interface IBookingRepository
    {
        Task<BookingDto?> GetAsync(long id);

        Task<List<BookingDto>> GetListAsync();

        Task<bool> PostAsync(AddBookingDto entity);

        Task<bool> UpdateAsync(UpdateBookingDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
