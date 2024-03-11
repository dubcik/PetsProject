
using Microsoft.EntityFrameworkCore;
using PetsProject.Server.Models;
using static PetsProject.Server.Query.Animal.GetAnimalsQuery;

namespace PetsProject.Server.Query.Users
{
    public class PutAnimalQuery
    {

        private readonly CustomerContext _dbContext;

        public PutAnimalQuery(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<AnimalDTO?> PutAnimalAsync(int id,int clientId, AnimalDTO animalDTO)
        {
            var Animal = await _dbContext.Animals.FindAsync(id);
            if (Animal == null)
            {
                return null;
            }
            var client = await _dbContext.Clients
                .Where(c => c.ClientId == clientId).SingleOrDefaultAsync();

            if (client == null)
            {
                return null;
            }

            var animalType = await _dbContext.AnimalTypes
                .Where(at => at.AnimalTypeId == animalDTO.AnimalTypeId)
                .SingleOrDefaultAsync();

            if (animalType == null)
            {
                return null;
            }

            Animal.AnimalId = animalDTO.AnimalId;
            Animal.Name = animalDTO.Name;
            Animal.AnimalTypeId = animalDTO.AnimalTypeId;
            Animal.AnimalType = animalType;
            Animal.ClientId = animalDTO.ClientId;
            Animal.Client = client;

            await _dbContext.SaveChangesAsync();

            var updatedUserDTO = AnimalDTO.From(Animal);
            return updatedUserDTO;
        }
    }
}
