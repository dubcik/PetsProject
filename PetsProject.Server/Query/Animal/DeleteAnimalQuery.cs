using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.Animal.PostAnimalQuery;

namespace PetsProject.Server.Query.Animal
{
    public class DeleteAnimalQuery
    {
        private readonly CustomerContext _dbContext;

        public DeleteAnimalQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<bool> DeleteAnimalAsync(int id)
        {
            var animal = await _dbContext.Animals.FindAsync(id);
            if (animal == null) return false;

            _dbContext.Animals.Remove(animal);
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
