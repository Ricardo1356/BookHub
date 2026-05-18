using DAL.Models;
using BL.DTOs.Publisher;

namespace BL.Services.Interfaces
{
    public interface IPublisherService : IBaseService<Publisher, PublisherDTO, PublisherCreateDTO, PublisherUpdateDTO>
    {
    }
}
