using Library_Shared.Base.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace Library_Shared.Base.Repositories
{
    public class BaseRepository<T, KeyType, AppDbContext> : IBaseRepository<T, KeyType, AppDbContext>
          where T : BaseEntity<KeyType>
          where AppDbContext : DbContext
    {
        protected readonly AppDbContext _context;
        protected readonly ILogger<BaseRepository<T, KeyType, AppDbContext>> _logger;

        public BaseRepository(AppDbContext context, ILogger<BaseRepository<T, KeyType, AppDbContext>> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> CountAsync()
        {
            try
            {
                return await _context.Set<T>().CountAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error counting entities of type {Entity}", typeof(T).Name);
                throw;
            }
        }

        async Task IBaseRepository<T, KeyType, AppDbContext>.AddAsync(T entity)
        {
            try
            {
                await _context.Set<T>().AddAsync(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Added new {EntityName} with Id {Id}", typeof(T).Name, entity.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding entity {EntityName}", typeof(T).Name);
                throw;
            }
        }

        async Task IBaseRepository<T, KeyType, AppDbContext>.DeleteAsync(KeyType id)
        {
            try
            {
                var entity = await _context.Set<T>().FindAsync(id);
                if (entity == null)
                {
                    _logger.LogWarning("{EntityName} with Id {Id} not found for deletion", typeof(T).Name, id);
                    return;
                }

                _context.Set<T>().Remove(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Deleted {EntityName} with Id {Id}", typeof(T).Name, id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting {EntityName} with Id {Id}", typeof(T).Name, id);
                throw;
            }
        }

        IQueryable<T> IBaseRepository<T, KeyType, AppDbContext>.GetAll()
        {
            _logger.LogDebug("Fetching all entities of type {EntityName}", typeof(T).Name);
            return _context.Set<T>().AsNoTracking();
        }

        async Task<T?> IBaseRepository<T, KeyType, AppDbContext>.GetByIdAsync(KeyType id)
        {
            try
            {
                var entity = await _context.Set<T>().FindAsync(id);

                if (entity == null)
                    _logger.LogWarning("{EntityName} with Id {Id} not found", typeof(T).Name, id);
                else
                    _logger.LogDebug("Fetched {EntityName} with Id {Id}", typeof(T).Name, id);

                return entity;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching {EntityName} with Id {Id}", typeof(T).Name, id);
                throw;
            }
        }

        async Task IBaseRepository<T, KeyType, AppDbContext>.UpdateAsync(T entity)
        {
            try
            {
                _context.Set<T>().Update(entity);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Updated {EntityName} with Id {Id}", typeof(T).Name, entity.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating {EntityName} with Id {Id}", typeof(T).Name, entity.Id);
                throw;
            }
        }
    }
}
