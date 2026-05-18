using BL.Common;
using BL.DTOs.Book;
using DAL.Models;

namespace BL.Services.Interfaces
{
    public interface IBookService : IPaginatedService<Book, BookDTO, BookCreateDTO, BookUpdateDTO, BookFilterDto>
    {
    }
}
