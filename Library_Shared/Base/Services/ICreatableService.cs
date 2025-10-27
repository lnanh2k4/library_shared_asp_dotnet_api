using Library_Shared.Base.Models;

namespace Library_Shared.Base.Services
{
    public interface ICreatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>
         where ResponseEntityDto : class
         where CreateEntityDto : class
         where UpdateEntityDto : class
         where Entity : BaseEntity<KeyType>
    {
        Task<ResponseEntityDto> CreateAsync(CreateEntityDto createEntityDto);
    }
}
