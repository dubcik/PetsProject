using static PetsProject.Server.Query.Users.PostUserQuery;

namespace PetsProject.Server.Query.Users
{
    public interface IUserPost
    {
        public Task<string> PostUsersAsync(AddUserDTO user);
    }
}
