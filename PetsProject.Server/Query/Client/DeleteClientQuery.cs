using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;

namespace PetsProject.Server.Query.Animal
{
    public class DeleteClientQuery
    {
        private readonly CustomerContext _dbContext;

        public DeleteClientQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> DeleteClientAsync(int id)
        {
            var client = await _dbContext.Clients.FindAsync(id);
            if (client == null) return false;

            _dbContext.Clients.Remove(client);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
