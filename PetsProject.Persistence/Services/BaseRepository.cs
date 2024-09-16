using Microsoft.EntityFrameworkCore;
using PetsProject.Persistence.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using PetsProject.Persistence.Migrations;

namespace PetsProject.Persistence.Services
{
    internal class BaseRepository<T> where T : class, IEntity
    {
        private readonly CustomerContext _dbContext;
        public BaseRepository(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }

        protected async Task<T?> GetAsync<T> (long id) where T : class, IEntity
        {
            T? response;
            try
            {
                response = await _dbContext.Set<T>()
                .Where(entity => entity.Id == id)
                .SingleOrDefaultAsync();
            }
            catch (Exception)
            {
                response = null;
            }
            return response;
        }

        protected async Task<List<T>> GetListAsync<T> () where T : class, IEntity
        {
            List<T> response;
            try
            {
                response = await _dbContext.Set<T>()
                    .ToListAsync();
            }
            catch (Exception)
            {
                response = new List<T>();
            }
            return response;
        }

        protected async Task<bool> CreateAsync<T>(T entity) where T : class, IEntity
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            try
            {
                await _dbContext.Set<T>().AddAsync(entity);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Can't create {typeof(T).ShortDisplayName()}", ex);
            }

            return true;
        }

        protected async Task<bool> UpdateAsync<T>(T entity) where T : class, IEntity
        {
            if (entity == null)
            {
                throw new ArgumentNullException(nameof(entity));
            }
            try
            {
                var existingEntity = await _dbContext.Set<T>().FindAsync(entity.Id);
                if (existingEntity == null)
                {
                    return false;
                }
                _dbContext.Entry(existingEntity).CurrentValues.SetValues(entity);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        protected async Task<bool> DeleteAsync<T>(long id) where T : class, IEntity
        {
            try
            {
                var existingEntity = await _dbContext.Set<T>().FindAsync(id);
                if (existingEntity == null)
                {
                    return false;
                }
                _dbContext.Set<T>().Remove(existingEntity);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting the entity: {ex.Message}");
                return false;
            }
        }
    }
}
