using Library_Shared.Base.Models;

namespace Library_Shared.Base.Repositories
{
    public interface IBaseRepository<T,KeyType> where T : BaseEntity<KeyType>
    {
        Task<T?> GetByIdAsync(KeyType id);
        IQueryable<T> GetAll();
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(KeyType id);
        Task<int> CountAsync();
    }
}
