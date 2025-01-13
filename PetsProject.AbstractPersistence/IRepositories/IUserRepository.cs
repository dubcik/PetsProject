using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.AbstractPersistence.IRepositories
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
