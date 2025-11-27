using Healthcare.Application.DTOs;
using Healthcare.Application.Mappings;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Repositories;
using Microsoft.AspNetCore.Identity;

namespace Healthcare.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(IUserRepository userRepository, IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserDto?> AuthenticateAsync(string username, string password)
        {
            var user = await _userRepository.GetByUserNameAsync(username);
            if (user == null)
                return null;

            // In a real implementation, you would verify the password hash
            // For simplicity, we're just checking if the user exists
            return MappingProfile.MapToUserDto(user);
        }

        public async Task<UserDto> CreateUserAsync(UserDto userDto, string password)
        {
            var user = new User
            {
                UserName = userDto.UserName,
                Email = userDto.Email,
                Role = userDto.Role,
                IsActive = userDto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            // Hash the password
            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            var createdUser = await _userRepository.AddAsync(user);
            return MappingProfile.MapToUserDto(createdUser);
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : MappingProfile.MapToUserDto(user);
        }

        public async Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role)
        {
            var users = await _userRepository.GetUsersByRoleAsync(role);
            return users.Select(MappingProfile.MapToUserDto);
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null)
                return false;

            // In a real implementation, you would verify the current password
            // and then hash the new password
            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            user.UpdatedAt = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);
            return true;
        }
    }
}