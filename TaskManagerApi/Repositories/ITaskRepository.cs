using TaskManagerApi.Entities;

namespace TaskManagerApi.Repositories;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetByUserIdAsync(int userId);
    Task<TaskItem?> GetByIdAsync(int id);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
}