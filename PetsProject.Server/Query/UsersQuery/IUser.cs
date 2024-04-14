using static PetsProject.Server.Query.UsersQuery.UserService;

namespace PetsProject.Server.Query.UsersQuery
{
    public interface IUser
    {
        public Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        public Task<UserDTO> GetUsersByIdAsync(long id);
        public Task<string> PostUsersAsync(AddUserDTO addUserDTO);
        public Task<string> PutUsersAsync(long id, AddUserDTO addUserDTO);
        public Task<bool> DeleteUserAsync(long id);
    }
}
