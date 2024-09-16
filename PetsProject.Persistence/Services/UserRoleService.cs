
using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class UserRoleService : BaseRepository<UserRole>, IUserRoleRepository
    {
        public UserRoleService(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<UserRoleDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync<UserRole>(id);
            return entity?.ToDto();
        }

        public async Task<List<UserRoleDto>> GetListAsync()
        {
            var entity = await base.GetListAsync<UserRole>();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddUserRoleDto entity)
        {
            return await base.CreateAsync<UserRole>(UserRoleExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateUserRoleDto entity)
        {
            return await base.UpdateAsync<UserRole>(UserRoleExtention.FromDto(entity));
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync<UserRole>(id);
        }
    }
}
