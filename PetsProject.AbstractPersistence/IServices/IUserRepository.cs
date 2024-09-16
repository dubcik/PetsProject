using PetsProject.AbstractPersistence.Dto;
using PetsProject.Persistence.Models;

namespace PetsProject.AbstractPersistence.IServices
{
    public interface IUserRepository
    {
        Task<UserDto?> GetAsync(long id);

        Task<List<UserDto>> GetListAsync();

        Task<bool> PostAsync(AddUserDto entity);

        Task<bool> UpdateAsync(UpdateUserDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
