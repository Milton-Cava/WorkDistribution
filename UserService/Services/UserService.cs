using UserService.DTOs;
using UserService.Interfaces;
using UserService.Models;

namespace UserService.Services
{
    public class UserServiceManager : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserServiceManager(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return users.Select(u => new UserDto
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                IsActive=u.IsActive,
                CreatedAt = u.CreatedAt,
            });
        }
        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetUserByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };
        }
         public async Task<UserDto?> CreateUserAsync(CreateUserDto userDto)
        {
           //valdiar si el correo ya existe
           if(await _userRepository.ExistsEmailAsync(userDto.Email))
           {
                return null;    
           }

            //mapear dTo a entidad
            var user = new User
            {
                Name = userDto.Name,
                Email = userDto.Email,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            // guradar en la db 
            var createdUser = await _userRepository.CreateAsync(user);

            return new UserDto
            {
                Id = createdUser.Id,
                Name = createdUser.Name,
                Email = createdUser.Email,
                IsActive = createdUser.IsActive,
                CreatedAt = createdUser.CreatedAt
            };
        }
    }
}
