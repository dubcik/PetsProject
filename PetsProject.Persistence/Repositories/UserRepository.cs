
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<UserDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync(id);
            return entity?.ToDto();
        }

        public async Task<List<UserDto>> GetListAsync()
        {
            var entity = await base.GetListAsync();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddUserDto entity)
        {
            return await base.CreateAsync(UserExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateUserDto entity)
        {
            return await base.UpdateAsync(UserExtention.FromDto(entity));
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync(id);
        }
    }
}
