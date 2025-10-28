using AutoMapper;
using AutoMapper.QueryableExtensions;
using Library_Shared.Base.Models;
using Library_Shared.Base.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Library_Shared.Base.Services
{
    public class BaseService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType, AppDbContext> :
          ICreatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>,
        IUpdatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>,
        IDeletableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>,
        IRetrievableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType>
         where ResponseEntityDto : class
         where CreateEntityDto : class
         where UpdateEntityDto : class
         where Entity : BaseEntity<KeyType>
        where AppDbContext: DbContext
    {
        protected readonly IBaseRepository<Entity, KeyType, AppDbContext> _baseRepository;
        protected readonly IMapper _mapper;

        public BaseService(IBaseRepository<Entity, KeyType, AppDbContext> baseRepository, IMapper mapper)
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
                await ValidateBeforeCreateAsync(createEntityDto, entity);
                entity = await ModifyEntityBeforeCreateAsync(entity);
                await _baseRepository.AddAsync(entity);
                return _mapper.Map<ResponseEntityDto>(await _baseRepository.GetByIdAsync(entity.Id!));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }

        protected virtual Task ValidateBeforeCreateAsync(CreateEntityDto createDto, Entity entity)
        {
            return Task.CompletedTask;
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
                await ValidateBeforeDeleteAsync(id);
                await _baseRepository.DeleteAsync(id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return true;
        }

        protected virtual Task ValidateBeforeDeleteAsync(KeyType? id)
        {
           return Task.CompletedTask;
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
                await ValidateBeforeUpdateAsync(updateEntityDto, entity);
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

        protected virtual Task ValidateBeforeUpdateAsync(UpdateEntityDto updateEntityDto, Entity entity)
        {
            return Task.CompletedTask;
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
