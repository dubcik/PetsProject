using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.Users.PostUserQuery;

namespace PetsProject.Server.Query.Users
{
    public class DeleteUserQuery : IUserDelete
    {
        private readonly CustomerContext _dbContext;

        public DeleteUserQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _dbContext.Users.FindAsync(id);
            if (user == null) return false;

            _dbContext.Users.Remove(user);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
