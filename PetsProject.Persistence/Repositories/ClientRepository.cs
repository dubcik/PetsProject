
using PetsProject.AbstractPersistence.Dtos;
using PetsProject.AbstractPersistence.IRepositories;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal class ClientRepository : BaseRepository<Client>, IClientRepository
    {
        public ClientRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<ClientDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync(id);
            return entity?.ToDto();
        }

        public async Task<List<ClientDto>> GetListAsync()
        {
            var entity = await base.GetListAsync();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddClientDto entity)
        {
            return await base.CreateAsync(ClientExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateClientDto entity)
        {
            return await base.UpdateAsync(ClientExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync(id);
        }

    }
}
