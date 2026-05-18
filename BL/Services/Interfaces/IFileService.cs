using Microsoft.AspNetCore.Http;

namespace BL.Services.Interfaces
{
    public interface IFileService
    {
        Task<string> SaveAsync(IFormFile file);
        Task DeleteAsync(string? filePath);
    }
}
