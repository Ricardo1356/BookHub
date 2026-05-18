using BL.DTOs.User;
using DAL.Models;

namespace BL.Services.Interfaces
{
    public interface IUserService : IBaseService<User, UserDTO, UserCreateDTO, UserUpdateDTO>
    {
    }
}
