namespace BL.Services.Interfaces
{
    public interface IBaseService<TEntity, TDto, TCreateDto, TUpdateDto>
       where TEntity : class
    {
        Task<List<TDto>> GetAllAsync();
        Task<TDto?> GetByIdAsync(int id);
        Task<int> CreateAsync(TCreateDto createDto);
        Task<TDto?> UpdateAsync(int id, TUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
    }

}
