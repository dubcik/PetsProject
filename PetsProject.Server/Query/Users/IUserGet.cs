using static PetsProject.Server.Query.Users.GetUserQuery;

namespace PetsProject.Server.Query.Users
{
    public interface IUserGet
    {
        public Task<IEnumerable<UserDTO>> GetAllUsersAsync();

        public Task<UserDTO> GetUsersByIdAsync(int id);
    }
}
