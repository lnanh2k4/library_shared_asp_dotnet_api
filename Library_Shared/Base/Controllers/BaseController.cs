using Library_Shared.Base.Models;
using Library_Shared.Base.Services;
using Library_Shared.Base.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using System.Collections.Generic;
using System.Linq;

namespace Khmua.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BaseController<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> : ControllerBase
        where ResponseEntityDto : class
        where CreateEntityDto : class
        where UpdateEntityDto : class
        where Entity : BaseEntity<KeyType>
    {
        protected readonly ICreatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> _createService;
        protected readonly IDeletableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> _deleteSerivce;
        protected readonly IUpdatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> _updateService;
        protected readonly IRetrievableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> _readService;


        public BaseController(ICreatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> createService, IDeletableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> deleteSerivce, IUpdatableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> updateService, IRetrievableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> readService)
        {
            _createService = createService;
            _deleteSerivce = deleteSerivce;
            _updateService = updateService;
            _readService = readService;
        }

        [Authorize]
        [HttpPost]
        public virtual async Task<ActionResult<ApiResponse<ResponseEntityDto>>> Post([FromBody] CreateEntityDto dto)
        {
            if(_createService == null)
            {
                return Ok(ApiResponse<IQueryable<ResponseEntityDto>>.FailResponse("This api is not supported"));
            }
            try
            {
                var result = await _createService.CreateAsync(dto);
                return StatusCode(StatusCodes.Status201Created,
    ApiResponse<ResponseEntityDto>.SuccessResponse(result));

            }
            catch (Exception ex) {
                var Errors = new List<string>();
                Errors.Add(ex.Message);
                return Ok(ApiResponse<object>.FailResponse("Cannot create entity", Errors));
            }
        }
        [Authorize]
        [HttpPut("{id}")]
        public virtual async Task<ActionResult<ApiResponse<ResponseEntityDto>>> Put([FromRoute] KeyType id, [FromBody] UpdateEntityDto dto)
        {
            if (_updateService == null)
            {
                return Ok(ApiResponse<IQueryable<ResponseEntityDto>>.FailResponse("This api is not supported"));
            }
            try
            {
                var result = await _updateService.UpdateAsync(id, dto);
                return Ok(ApiResponse<ResponseEntityDto>.SuccessResponse(result));
            }
            catch (Exception ex) {
                var Errors = new List<string>();
                Errors.Add(ex.Message);
                return Ok(ApiResponse<object>.FailResponse("Cannot update entity", Errors));
            }
        }
        [Authorize]
        [HttpDelete("{id}")]
        public virtual async Task<ActionResult<ApiResponse<bool>>> Delete([FromRoute] KeyType id)
        {
            if (_deleteSerivce == null)
            {
                return Ok(ApiResponse<IQueryable<ResponseEntityDto>>.FailResponse("This api is not supported"));
            }
            try
            {
                var result = await _deleteSerivce.DeleteAsync(id);
                return Ok(ApiResponse<bool>.SuccessResponse(result));
            }
            catch (Exception ex) {
                var Errors = new List<string>();
                Errors.Add(ex.Message);
                return Ok(ApiResponse<object>.FailResponse("Cannot delete entity", Errors));
            }
        }

        [HttpGet("{key}")]
        public async Task<ActionResult<ApiResponse<ResponseEntityDto?>>> Get([FromRoute] KeyType key)
        {
            if (_readService == null)
            {
                return Ok(ApiResponse<ResponseEntityDto>.FailResponse("This api is not supported"));
            }
            try
            {
                if (key == null)
                {
                    return Ok(ApiResponse<ResponseEntityDto>.FailResponse("Key must not be empty"));
                }
                return Ok(ApiResponse<ResponseEntityDto>.SuccessResponse((ResponseEntityDto?)await _readService.GetByIdAsync(key)));
            }
            catch (Exception ex)
            {
                var Errors = new List<string>();
                Errors.Add(ex.Message);
                return Ok(ApiResponse<object>.FailResponse("Cannot get entity", Errors));
            }

        }

    }

    public class ODataBaseController<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> : ODataController
       where ResponseEntityDto : class
       where CreateEntityDto : class
       where UpdateEntityDto : class
       where Entity : BaseEntity<KeyType>
    {
        protected readonly IRetrievableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> _readService;
        public ODataBaseController(IRetrievableService<ResponseEntityDto, CreateEntityDto, UpdateEntityDto, Entity, KeyType> readService)
        {
            _readService = readService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<IQueryable<ResponseEntityDto>>>> Get(ODataQueryOptions<ResponseEntityDto> options)
        {
            if (_readService == null)
            {
                return Ok(ApiResponse<IQueryable<ResponseEntityDto>>.FailResponse("This api is not supported"));
            }
            try
            {
                var baseQuery = await _readService.GetAllQueryable();
                //Apply filter
                var finalQuery = options.ApplyTo(baseQuery);
                //Return Response
                var response = ApiResponse<object>.SuccessResponse(finalQuery);
                return Ok(response);
            }
            catch (Exception ex)
            {

                var Errors = new List<string>();
                Errors.Add(ex.Message);
                return Ok(ApiResponse<object>.FailResponse("Cannot get list", Errors));
            }

        }

    }
}
