using VideoGamesLibrary.Application.Dtos;
using VideoGamesLibrary.Domain.Entities;

namespace VideoGamesLibrary.Application.Interfaces;

public interface IUserService
{
    Task<LoginResultDto> Login(LoginRequestDto loginRequestDto);
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto> AddAsync(CreateUserDto dto);
    Task<bool> UpdateAsync(int id, UpdateUserDto dto);
    Task<bool> DeleteAsync(int id);
}
