using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.Core.Services
{
    public interface IUsersReadService
    {
        public Task<IEnumerable<UserDto>> GetAllUsersAsync();
        public Task<UserDto?> GetUserByIdAsync(long id);
    }
}
