using TaskManagerApi.Entities;
using TaskManagerApi.Entities.Enums;

namespace TaskManagerApi.Repositories;

public interface ITaskRepository
{
    Task<(List<TaskItem> Items, int TotalCount)> GetPagedAsync(
        int userId, TaskItemStatus? status, TaskPriority? priority,
        int? categoryId, int page, int pageSize);

    Task<Dictionary<TaskItemStatus, int>> GetStatusCountsAsync(int userId);

    Task<TaskItem?> GetByIdAsync(int id);
    Task AddAsync(TaskItem task);
    Task UpdateAsync(TaskItem task);
    Task DeleteAsync(TaskItem task);
}