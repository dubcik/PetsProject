using static PetsProject.Server.Query.Users.GetUserQuery;
using static PetsProject.Server.Query.Users.PostUserQuery;

namespace PetsProject.Server.Query.Users
{
    public interface IUser : IUserGet, IUserPost, IUserPut, IUserDelete
    {
    }
}
