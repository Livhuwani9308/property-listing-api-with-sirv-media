using GenCoreAPI.Entities;
using GenCoreAPI.Entities.DTOs;

namespace GenCoreAPI.Services.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponseWithToken<UserDto>> LoginAsync(LoginDto model);
        Task<ApiResponse<UserDto>> RegisterAsync(User model);
        Task<ApiResponse<List<UserDto>>> GetUsersListAsync();
        Task<ApiResponse<UserDto>> SearchUserAsync(SearchUserModelDto model);
        Task<ApiResponse<UserDto>> UpdateUserAsync(int id, UserDto model);
        Task<ApiResponse<bool>> ResetPasswordAsync(int id, ResetPasswordDto model);
        Task<ApiResponse<bool>> DeleteUserAsync(int id);
    }
}
