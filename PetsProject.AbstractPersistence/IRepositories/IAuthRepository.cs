
namespace PetsProject.AbstractPersistence.IRepositories
{
    public interface IAuthRepository
    {
        Task<string?> GetAsync(long id);
    }
}
