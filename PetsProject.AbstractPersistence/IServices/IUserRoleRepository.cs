using PetsProject.AbstractPersistence.Dto;
using PetsProject.Persistence.Models;

namespace PetsProject.AbstractPersistence.IServices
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
