using UserManagementAPI.Models;
using UserManagementAPI.Repositories;

namespace UserManagementAPI.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToUserResponseDto);
        }

        public async Task<UserResponseDto?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user != null ? MapToUserResponseDto(user) : null;
        }

        public async Task<UserResponseDto> CreateUserAsync(UserCreateDto userCreateDto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(userCreateDto.Email);
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists.");

            var user = new User
            {
                FirstName = userCreateDto.FirstName,
                LastName = userCreateDto.LastName,
                Email = userCreateDto.Email,
                Password = userCreateDto.Password, // In production, hash this password
                PhoneNumber = userCreateDto.PhoneNumber,
                Department = userCreateDto.Department,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var createdUser = await _userRepository.CreateAsync(user);
            return MapToUserResponseDto(createdUser);
        }

        public async Task<UserResponseDto?> UpdateUserAsync(int id, UserUpdateDto userUpdateDto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
                return null;

            // Check if email is being changed and if it already exists
            if (!string.IsNullOrEmpty(userUpdateDto.Email) && userUpdateDto.Email != user.Email)
            {
                var emailExists = await _userRepository.EmailExistsAsync(userUpdateDto.Email);
                if (emailExists)
                    throw new InvalidOperationException("User with this email already exists.");
            }

            // Update only the properties that are provided
            if (!string.IsNullOrEmpty(userUpdateDto.FirstName))
                user.FirstName = userUpdateDto.FirstName;

            if (!string.IsNullOrEmpty(userUpdateDto.LastName))
                user.LastName = userUpdateDto.LastName;

            if (!string.IsNullOrEmpty(userUpdateDto.Email))
                user.Email = userUpdateDto.Email;

            if (userUpdateDto.PhoneNumber != null)
                user.PhoneNumber = userUpdateDto.PhoneNumber;

            if (userUpdateDto.Department != null)
                user.Department = userUpdateDto.Department;

            if (userUpdateDto.IsActive.HasValue)
                user.IsActive = userUpdateDto.IsActive.Value;

            var updatedUser = await _userRepository.UpdateAsync(user);
            return MapToUserResponseDto(updatedUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }

        private static UserResponseDto MapToUserResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Department = user.Department,
                CreatedAt = user.CreatedAt,
                UpdatedAt = user.UpdatedAt,
                IsActive = user.IsActive
            };
        }
    }
}
