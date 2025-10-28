using Library_Shared.Base.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Shared.Base.Repositories
{
    public interface IBaseRepository<T, KeyType, AppDbContext> 
          where T : BaseEntity<KeyType>
          where AppDbContext : DbContext
    {
        Task<T?> GetByIdAsync(KeyType id);
        IQueryable<T> GetAll();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(KeyType id);
        Task<int> CountAsync();
    }
}
