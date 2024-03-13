using static PetsProject.Server.Query.UsersQuery.UserService;

namespace PetsProject.Server.Query.UsersQuery
{
    public interface IUser
    {
        public Task<IEnumerable<UserDTO>> GetAllUsersAsync();
        public Task<UserDTO> GetUsersByIdAsync(int id);
        public Task<string> PostUsersAsync(AddUserDTO user);
        public Task<string> PutUsersAsync(AddUserDTO userDTO);
        public Task<bool> DeleteUserAsync(int id);
    }
}
