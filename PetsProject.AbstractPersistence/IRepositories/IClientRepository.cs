using PetsProject.AbstractPersistence.Dtos;

namespace PetsProject.AbstractPersistence.IRepositories
{
    public interface IClientRepository
    {
        Task<ClientDto?> GetAsync(long id);

        Task<List<ClientDto>> GetListAsync();

        Task<bool> PostAsync(AddClientDto entity);

        Task<bool> UpdateAsync(UpdateClientDto entity);

        Task<bool> DeleteAsync(long id);
    }
}
