using BL.DTOs.Genre;
using DAL.Models;

namespace BL.Services.Interfaces
{
    public interface IGenreService : IBaseService<Genre, GenreDTO, GenreCreateDTO, GenreUpdateDTO>
    {
    }
}
