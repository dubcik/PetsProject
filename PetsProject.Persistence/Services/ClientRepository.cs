
using PetsProject.AbstractPersistence.Dto;
using PetsProject.AbstractPersistence.IServices;
using PetsProject.Persistence.Migrations;
using PetsProject.Persistence.ModelExtentions;
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Services
{
    internal class ClientRepository : BaseRepository<Client>, IClientRepository
    {
        public ClientRepository(CustomerContext dbContext) : base(dbContext)
        {
        }

        public async Task<ClientDto?> GetAsync(long id)
        {
            var entity = await base.GetAsync<Client>(id);
            return entity?.ToDto();
        }

        public async Task<List<ClientDto>> GetListAsync()
        {
            var entity = await base.GetListAsync<Client>();
            return entity.ToListDto();
        }

        public async Task<bool> PostAsync(AddClientDto entity)
        {
            return await base.CreateAsync<Client>(ClientExtention.FromDto(entity));
        }

        public async Task<bool> UpdateAsync(UpdateClientDto entity)
        {
            return await base.UpdateAsync<Client>(ClientExtention.FromDto(entity));
        }
        public async Task<bool> DeleteAsync(long id)
        {
            return await base.DeleteAsync<Client>(id);
        }

    }
}
