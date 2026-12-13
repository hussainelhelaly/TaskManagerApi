using TaskManagerApi.Entities;

namespace TaskManagerApi.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> UsernameExistsAsync(string username);
    Task AddAsync(User user);
    Task<List<User>> GetAllAsync();
}