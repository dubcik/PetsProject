using PetsProject.AbstractPersistence.Dto;

namespace PetsProject.AbstractPersistence.IServices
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
