using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class UsersReadService : IUsersReadService
    {
        private readonly IUserRepository _userService;

        public UsersReadService(IUserRepository userService) : base()
        {
            _userService = userService;
        }
        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            return await _userService.GetListAsync();
        }
        public async Task<UserDto?> GetUserByIdAsync(long id)
        {
            return await _userService.GetAsync(id);
        }
    }
}
