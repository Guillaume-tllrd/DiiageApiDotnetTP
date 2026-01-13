using VideoGamesLibrary.Application.Dtos;
using VideoGamesLibrary.Application.Interfaces;
using VideoGamesLibrary.Domain.Entities;
using VideoGamesLibrary.Domain.Repositories;

namespace VideoGamesLibrary.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenGenerator _tokenGenerator;
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IUserRepository userRepository, ITokenGenerator tokenGenerator, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _tokenGenerator = tokenGenerator;
            _passwordHasher = passwordHasher;
        }

        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _userRepository.GetAllAsync();
            return users.Select(MapToDto).ToList();
        }

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user == null ? null : MapToDto(user);
        }

        public async Task<LoginResultDto> Login(LoginRequestDto request)
        {
            var user = await _userRepository.GetByUsernameAsync(request.Username);
            if (user == null)
            {
                return new LoginResultDto
                {
                    Success = false,
                    ErrorMessage = "Invalid username or password."
                };
            }

            var valid = _passwordHasher.VerifyPassword(user.Password, request.Password);
            if (!valid)
            {
                return new LoginResultDto
                {
                    Success = false,
                    ErrorMessage = "Invalid username or password."
                };
            }

            var token = _tokenGenerator.GenerateToken(user);

            return new LoginResultDto
            {
                Success = true,
                Token = token
            };
        }

        public async Task<UserDto> AddAsync(CreateUserDto dto)
        {
            var hashedPassword = _passwordHasher.HashPassword(dto.Password);
            var user = new User
            {
                Username = dto.Username,
                Password = hashedPassword,
                Email = dto.Email
            };

            var created = await _userRepository.AddAsync(user);
            return MapToDto(created);
        }
        public async Task<bool> UpdateAsync(int id, UpdateUserDto dto)
        {
            var existing = await _userRepository.GetByIdAsync(id);
            var hashedPassword = _passwordHasher.HashPassword(dto.Password);
            if (existing == null)
            {
                return false;
            }

            existing.Username = dto.Username;
            existing.Email = dto.Email;
            existing.Password = hashedPassword;
            existing.Role = dto.Role;

            return await _userRepository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }
        private static UserDto MapToDto(User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Password = user.Password,
                Email = user.Email,
                Role = user.Role
            };
        }
    }
}
