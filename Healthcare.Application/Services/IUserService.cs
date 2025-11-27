using Healthcare.Application.DTOs;

namespace Healthcare.Application.Services
{
    public interface IUserService
    {
        Task<UserDto?> AuthenticateAsync(string username, string password);
        Task<UserDto> CreateUserAsync(UserDto userDto, string password);
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<IEnumerable<UserDto>> GetUsersByRoleAsync(string role);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    }
}