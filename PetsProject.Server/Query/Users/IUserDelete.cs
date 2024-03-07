using static PetsProject.Server.Query.Users.PostUserQuery;

namespace PetsProject.Server.Query.Users
{
    public interface IUserDelete
    {
        public Task<bool> DeleteUserAsync(int id);
    }
}
