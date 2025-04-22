using Microsoft.EntityFrameworkCore;
using PetsProject.Persistence.Models;
using PetsProject.Persistence.Migrations;
using System.Data;
using PetsProject.Core.Exceptions;
using PetsProject.Core.Helper;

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
                throw new ValidationException("Argument Null Exception");
            }
            try
            {
                await _dbContext.Set<T>().AddAsync(entity);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                var displayName = DisplayNameHelper.GetDisplayName<T>();
                throw new CannotCreateException(displayName, ex.ToString());
            }

            return true;
        }

        protected async Task<bool> UpdateAsync(T entity)
        {
            if (entity == null)
            {
                throw new ValidationException("Argument Null Exception");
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
            catch (Exception ex)
            {
                var errorMessage = $"An error occurred while updating the entity: {ex.Message}";
                var displayName = DisplayNameHelper.GetDisplayName<T>();
                throw new CannotUpdateException(displayName, errorMessage);
            }
        }

        protected async Task<bool> DeleteAsync(long id)
        {
            try
            {
                var existingEntity = await _dbContext.Set<T>().FindAsync(id) ?? throw new NotFoundException(typeof(T).Name, id);
                _dbContext.Set<T>().Remove(existingEntity);
                await _dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                var errorMessage = $"An error occurred while deleting the entity: {ex.Message}";

                var displayName = DisplayNameHelper.GetDisplayName<T>();
                throw new CannotDeleteException(displayName, errorMessage);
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
