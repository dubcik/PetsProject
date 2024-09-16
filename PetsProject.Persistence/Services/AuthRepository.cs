using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class AuthRepository : IAuthRepository
    {
        public AuthRepository(CustomerContext dbContext)
        {
        }

        public async Task<AnimalDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync<Animal>(id);
            return entity?.ToDto();
        }
    }
}