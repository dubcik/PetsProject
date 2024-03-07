using static PetsProject.Server.Query.Users.GetUserQuery;
using static PetsProject.Server.Query.Users.PostUserQuery;

namespace PetsProject.Server.Query.Users
{
    public interface IUserPut
    {
        public Task<UserDTO> PutUsersAsync(int id, AddUserDTO userDTO);
    }
}
