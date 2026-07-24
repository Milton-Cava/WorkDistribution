using UserService.DTOs;
using UserService.Models;

namespace UserService.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User?> GetUserByIdAsync(int id);
        Task<User> CreateAsync(User user);
        Task<bool> ExistsEmailAsync(string email);

    }
}
