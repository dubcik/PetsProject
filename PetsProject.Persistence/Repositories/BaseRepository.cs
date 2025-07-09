
using PetsProject.Persistence.Models;

namespace PetsProject.Persistence.Repositories
{
    internal abstract class BaseRepository<T> where T : class, IEntity
    {
        public readonly Repository<T> _repository;
        public BaseRepository(Repository<T> repository)
        {
            _repository = repository;
        }
        protected async Task<Dto?> GetAsync<Dto>(long id, Func<T,Dto> toDto)
        {
            var entity = await _repository.GetAsync(id);
            return toDto(entity);
        }
    }
}
