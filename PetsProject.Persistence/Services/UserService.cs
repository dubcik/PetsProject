
using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class UserService : BaseRepository<User>, IUserRepository
    {
        public UserService(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<UserDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync<User>(id);
            return entity?.ToDto();
        }

        public async Task<List<UserDto>> GetListAsync()
        {
            var entity = await base.GetListAsync<User>();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddUserDto entity)
        {
            return await base.CreateAsync<User>(UserExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateUserDto entity)
        {
            return await base.UpdateAsync<User>(UserExtention.FromDto(entity));
        }

        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync<User>(id);
        }
    }
}
