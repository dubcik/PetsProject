using PetsProject.AbstractPersistence.Dtos;
using PetsProject.Persistence.Models;

namespace PetsProject.AbstractPersistence.IRepositories
{
    public interface IUserRoleRepository
    {
        Task<UserRoleDto?> GetAsync(long id);

        Task<List<UserRoleDto>> GetListAsync();

        Task<bool> PostAsync(AddUserRoleDto entity);

        Task<bool> UpdateAsync(UpdateUserRoleDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
