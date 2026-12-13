using TaskManagerApi.DTOs.Responses;

namespace TaskManagerApi.Services;

public interface IUserService
{
    Task<List<UserResponse>> GetAllUsersAsync();
}