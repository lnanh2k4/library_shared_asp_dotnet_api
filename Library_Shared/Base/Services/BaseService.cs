using AutoMapper;
using AutoMapper.QueryableExtensions;
using Library_Shared.Base.Models;
using Library_Shared.Base.Repositories;

namespace Library_Shared.Base.Services
{
    public class BaseService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> :
          ICreatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>,
        IUpdatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>,
        IDeletableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>,
        IRetrievableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>
         where ResponseEntityDto : class
         where CreateEntityDto : class
         where UpdateEntityDto : class
         where Entity : BaseEntity<KeyType>
    {
        protected readonly IBaseRepository<Entity, KeyType> _baseRepository;
        protected readonly IMapper _mapper;

        public BaseService(IBaseRepository<Entity, KeyType> baseRepository, IMapper mapper)
        {
            _baseRepository = baseRepository;
            _mapper = mapper;
        }

        async Task<ResponseEntityDto> ICreatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>.CreateAsync(CreateEntityDto createEntityDto)
        {
            var entity = _mapper.Map<Entity>(createEntityDto);
            if (entity == null)
            {
                throw new InvalidOperationException("Cannot convert entity successfully");
            }
            try
            {
                entity = await ModifyEntityBeforeCreateAsync(entity);
                await _baseRepository.AddAsync(entity);
                return _mapper.Map<ResponseEntityDto>(await _baseRepository.GetByIdAsync(entity.Id!));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        protected virtual Task<Entity> ModifyEntityBeforeCreateAsync(Entity entity)
        {
            return Task.FromResult(entity);
        }

        protected virtual Task<Entity> ModifyEntityBeforeUpdateAsync(Entity entity)
        {
            return Task.FromResult(entity);
        }

        async Task<bool> IDeletableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>.DeleteAsync(KeyType id)
        {
            try
            {
                await _baseRepository.DeleteAsync(id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return true;
        }

        async Task<ResponseEntityDto>? IUpdatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>.UpdateAsync(KeyType id, UpdateEntityDto updateEntityDto)
        {
            var entity = await _baseRepository.GetByIdAsync(id);
            if (entity == null)
            {
                throw new InvalidOperationException("Cannot find entity by id");
            }
            try
            {
                _mapper.Map(updateEntityDto, entity);
                entity = await ModifyEntityBeforeUpdateAsync(entity);
                await _baseRepository.UpdateAsync(entity);
                return _mapper.Map<ResponseEntityDto>(await _baseRepository.GetByIdAsync(entity.Id!));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        public async Task<ResponseEntityDto>? GetByIdAsync(KeyType id)
        {
            var entity = await _baseRepository.GetByIdAsync(id);
            if (entity == null)
            {
                return null!;
            }
            return _mapper.Map<ResponseEntityDto>(entity);
        }

        public async Task<IQueryable<ResponseEntityDto>> GetAllQueryable()
        {
            var query = _baseRepository.GetAll();
            if (query == null)
            {
                return await Task.FromResult(Enumerable.Empty<ResponseEntityDto>().AsQueryable());
            }
            var projectedQuery = query.ProjectTo<ResponseEntityDto>(_mapper.ConfigurationProvider);
            return await Task.FromResult(projectedQuery);
        }
    }
}
