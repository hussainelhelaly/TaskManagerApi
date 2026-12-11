using TaskManagerApi.Entities;

namespace TaskManagerApi.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetByUserIdAsync(int userId);
    Task<Category?> GetByIdAsync(int id);
    Task<bool> NameExistsAsync(int userId, string name, int? excludeId = null);
    Task<bool> HasTasksAsync(int categoryId);
    Task AddAsync(Category category);
    Task UpdateAsync(Category category);
    Task DeleteAsync(Category category);
}