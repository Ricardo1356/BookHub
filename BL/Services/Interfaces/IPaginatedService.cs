using BL.Common;

namespace BL.Services.Interfaces
{
    public interface IPaginatedService<TEntity, TDto, TCreateDto, TUpdateDto, TFilterDto> : IBaseService<TEntity, TDto, TCreateDto, TUpdateDto>
        where TEntity : class
    {
        Task<PagedResult<TDto>> GetFilteredAsync(TFilterDto? filter = default, int pageNumber = 1, int pageSize = 20);
    }
}
