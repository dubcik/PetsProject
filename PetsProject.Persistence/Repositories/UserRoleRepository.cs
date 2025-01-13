
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class UserRoleRepository : BaseRepository<UserRole>, IUserRoleRepository
    {
        public UserRoleRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<UserRoleDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync(id);
            return entity?.ToDto();
        }

        public async Task<List<UserRoleDto>> GetListAsync()
        {
            var entity = await base.GetListAsync();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddUserRoleDto entity)
        {
            return await base.CreateAsync(UserRoleExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateUserRoleDto entity)
        {
            return await base.UpdateAsync(UserRoleExtention.FromDto(entity));
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync(id);
        }
    }
}
