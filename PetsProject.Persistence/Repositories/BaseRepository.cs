using Microsoft.EntityFrameworkCore;
using PetsProject.Persistence.Models;
using Microsoft.EntityFrameworkCore.Infrastructure;
using PetsProject.Persistence.Migrations;
using Azure;
using System.Data;

namespace PetsProject.Persistence.Repositories
{
    internal class BaseRepository<T> where T : class, IEntity
    {
        protected readonly CustomerContext _dbContext;
        public BaseRepository(CustomerContext dbContext)
        {
            _dbContext = dbContext;
        }

        protected IQueryable<T> Read()
        {
            return _dbContext.Set<T>();
        }

        protected IQueryable<T> ReadById(long id)
        {
            return Read()
                    .Where(entity => entity.Id == id);
        }

        protected async Task<T?> GetAsync(long id)
        {
            T? response;
            try
            {
                response = await ReadById(id)
                .SingleOrDefaultAsync();
            }
            catch (Exception)
            {
                response = null;
            }
            return response;
        }

        protected async Task<List<T>> GetListAsync()
        {
            List<T> response;
            try
            {
                response = await Read()
                    .ToListAsync();
            }
            catch (Exception)
            {
                response = new List<T>();
            }
            return response;
        }

        protected async Task<bool> CreateAsync(T entity)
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

        protected async Task<bool> UpdateAsync(T entity)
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

        protected async Task<bool> DeleteAsync(long id)
        {
            try
            {
                var existingEntity = await _dbContext.Set<T>().FindAsync(id);
                if (existingEntity == null)
                {
                    throw new Exception("Not found");
                }
                _dbContext.Set<T>().Remove(existingEntity);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                var errorMessage = $"An error occurred while deleting the entity: {ex.Message}";
                Console.WriteLine(errorMessage);
                throw new Exception(errorMessage, ex);//create new exception
            }
        }

        /*
        protected async Task<ApiResponce[]> DeleteListAsync(long[] ids)
        {
            var a = new List<ApiResponce>();
            foreach (var id in ids)
            {
                try
                {

                    var existingEntity = await DeleteAsync(id);
                    a.Add(new ApiResponce(id, existingEntity));
                }
                catch (Exception ex)
                {
                    var errorMessage = $"An error occurred while deleting the entity: {ex.Message}";
                    Console.WriteLine(errorMessage);
                    a.Add(new ApiResponce(id, errorMessage,false));
                }
            }
            return a;
        }*/
        /*
        protected async Task<bool> DeleteAsync(long id)
        {
            try
            {
                var existingEntity = await _dbContext.Set<T>().FindAsync(id);
                if (existingEntity == null)
                {
                    throw Exception("Not found");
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
        */
    }
}
