using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class AuthRepository : IAuthRepository
    {
        public AuthRepository(CustomerContext dbContext)
        {
        }

        public async Task<string?> GetAsync(long id)
        {
           
            return string.Empty;
        }
    }
}