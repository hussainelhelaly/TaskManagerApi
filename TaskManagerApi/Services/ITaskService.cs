using TaskManagerApi.DTOs.Requests;
using TaskManagerApi.DTOs.Responses;

namespace TaskManagerApi.Services;

public interface ITaskService
{
    Task<PagedResponse<TaskResponse>> GetMyTasksAsync(int userId, TaskQueryParameters query);
    Task<List<TaskStatusReportItem>> GetStatusReportAsync(int userId);
    Task<ServiceResult<TaskResponse>> GetByIdAsync(int id, int userId);
    Task<ServiceResult<TaskResponse>> CreateAsync(CreateTaskRequest request, int userId);
    Task<ServiceResult<TaskResponse>> UpdateAsync(int id, UpdateTaskRequest request, int userId);
    Task<ServiceResult> DeleteAsync(int id, int userId);
}