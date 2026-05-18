using BL.DTOs.Book;
using DAL.Models;
using Mapster;

namespace BL.Mappings
{
    public static class BookMappingConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Book, BookDTO>
                .NewConfig()
                .Map(dest => dest.EditCount, src => src.Audit != null ? src.Audit.EditCount : 0)
                .Map(dest => dest.Editor, src => src.Audit != null ? src.Audit.Editor : null)
                .Map(dest => dest.UpdatedAt, src => src.Audit != null ? src.Audit.UpdatedAt : DateTime.Now);
        }
    }
}
