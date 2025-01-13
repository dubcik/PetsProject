

using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;

namespace PetsProject.Core.Services
{
    internal class UsersWriteService : IUsersWriteService
    {
        private readonly IUserRepository _userService;

        public UsersWriteService(IUserRepository userService) : base()
        {
            _userService = userService;
        }

        public async Task<bool> PostUsersAsync(AddUserDto addUsersDTO)
        {
            return await _userService.PostAsync(addUsersDTO);
        }
        public async Task<bool> PutUsersAsync(UpdateUserDto updateUserDto)
        {
            return await _userService.UpdateAsync(updateUserDto);
        }
        public async Task<bool> DeleteUsersAsync(long id)
        {
            return await _userService.DeleteAsync(id);
        }
    }
}
