using BL.DTOs.User;
using BL.Services.Interfaces;
using DAL.Models;
using Infrastructure.Repository;
using Mapster;

namespace BL.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<UserDTO>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Adapt<List<UserDTO>>();
        }

        public async Task<UserDTO?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user?.Adapt<UserDTO>();
        }
        public async Task<int> CreateAsync(UserCreateDTO createDto)
        {
            var exists = await _userRepository.ExistsAsync(createDto.Email);
            if (exists)
            {
                throw new InvalidOperationException("A user with this email already exists.");
            }

            var createdUser = await _userRepository.AddAsync(createDto.Adapt<User>());
            return createdUser.Id;
        }

        public async Task<UserDTO?> UpdateAsync(int id, UserUpdateDTO updateDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }

            if (updateDto.Username != null)
            {
                user.Username = updateDto.Username;
            }
            if (updateDto.Email != null)
            {
                user.Email = updateDto.Email;
            }

            var updatedUser = await _userRepository.UpdateAsync(user);
            return updatedUser.Adapt<UserDTO>();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            if (!await _userRepository.ExistsAsync(id))
            {
                return false;
            }
            await _userRepository.DeleteAsync(id);
            return true;
        }
    }
}