using Library_Shared.Base.Models;

namespace Library_Shared.Base.Services
{
    public interface IDeletableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>
        where ResponseEntityDto : class
         where CreateEntityDto : class
         where UpdateEntityDto : class
         where Entity : BaseEntity<KeyType>
    {
        Task<bool> DeleteAsync(KeyType id);
    }
}
