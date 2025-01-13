

using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IUsersWriteService
    {
        public Task<bool> PostUsersAsync(AddUserDto addUserDto);
        public Task<bool> PutUsersAsync(UpdateUserDto updateUserDto);
        public Task<bool> DeleteUsersAsync(long id);
    }
}
