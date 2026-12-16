using TaskManagerApi.Entities.Enums;
using TaskManagerApi.DTOs.Requests;
using TaskManagerApi.DTOs.Responses;
using TaskManagerApi.Entities;
using TaskManagerApi.Repositories;

namespace TaskManagerApi.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ICategoryRepository _categoryRepository;

    public TaskService(ITaskRepository taskRepository, ICategoryRepository categoryRepository)
    {
        _taskRepository = taskRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<PagedResponse<TaskResponse>> GetMyTasksAsync(int userId, TaskQueryParameters query)
    {
        var (tasks, totalCount) = await _taskRepository.GetPagedAsync(
            userId, query.Status, query.Priority, query.CategoryId, query.Page, query.PageSize);

        return new PagedResponse<TaskResponse>
        {
            Items = tasks.Select(ToResponse).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)query.PageSize)
        };
    }

    public async Task<List<TaskStatusReportItem>> GetStatusReportAsync(int userId)
    {
        var counts = await _taskRepository.GetStatusCountsAsync(userId);

        // Return every status, even the ones with zero tasks
        return Enum.GetValues<TaskItemStatus>()
            .Select(s => new TaskStatusReportItem
            {
                Status = s,
                Count = counts.GetValueOrDefault(s)
            })
            .ToList();
    }

    public async Task<ServiceResult<TaskResponse>> GetByIdAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task is null)
            return ServiceResult<TaskResponse>.Fail(ResultStatus.NotFound, "Task not found.");

        if (task.UserId != userId)
            return ServiceResult<TaskResponse>.Fail(ResultStatus.Forbidden, "You do not own this task.");

        return ServiceResult<TaskResponse>.Ok(ToResponse(task));
    }

    public async Task<ServiceResult<TaskResponse>> CreateAsync(CreateTaskRequest request, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

        if (category is null)
            return ServiceResult<TaskResponse>.Fail(ResultStatus.BadRequest, "Category does not exist.");

        if (category.UserId != userId)
            return ServiceResult<TaskResponse>.Fail(ResultStatus.Forbidden, "You do not own this category.");

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description,
            Status = request.Status,
            Priority = request.Priority,
            DueDate = request.DueDate,
            UserId = userId,
            CategoryId = category.Id,
            Category = category
        };

        await _taskRepository.AddAsync(task);
        return ServiceResult<TaskResponse>.Ok(ToResponse(task));
    }

    public async Task<ServiceResult<TaskResponse>> UpdateAsync(int id, UpdateTaskRequest request, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task is null)
            return ServiceResult<TaskResponse>.Fail(ResultStatus.NotFound, "Task not found.");

        if (task.UserId != userId)
            return ServiceResult<TaskResponse>.Fail(ResultStatus.Forbidden, "You do not own this task.");

        if (task.CategoryId != request.CategoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(request.CategoryId);

            if (category is null)
                return ServiceResult<TaskResponse>.Fail(ResultStatus.BadRequest, "Category does not exist.");

            if (category.UserId != userId)
                return ServiceResult<TaskResponse>.Fail(ResultStatus.Forbidden, "You do not own this category.");

            task.CategoryId = category.Id;
            task.Category = category;
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;

        await _taskRepository.UpdateAsync(task);
        return ServiceResult<TaskResponse>.Ok(ToResponse(task));
    }

    public async Task<ServiceResult> DeleteAsync(int id, int userId)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task is null)
            return ServiceResult.Fail(ResultStatus.NotFound, "Task not found.");

        if (task.UserId != userId)
            return ServiceResult.Fail(ResultStatus.Forbidden, "You do not own this task.");

        await _taskRepository.DeleteAsync(task);
        return ServiceResult.Ok();
    }

    private static TaskResponse ToResponse(TaskItem task) => new()
    {
        Id = task.Id,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Priority = task.Priority,
        DueDate = task.DueDate,
        CreatedAt = task.CreatedAt,
        CategoryId = task.CategoryId,
        CategoryName = task.Category?.Name ?? string.Empty
    };
}