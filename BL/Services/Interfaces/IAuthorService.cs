using BL.DTOs.Author;
using DAL.Models;

namespace BL.Services.Interfaces
{
    public interface IAuthorService : IBaseService<Author, AuthorDTO, AuthorCreateDTO, AuthorUpdateDTO>
    {

    }
}
