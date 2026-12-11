using TaskManagerApi.Entities.Enums;

namespace TaskManagerApi.DTOs.Requests;

public class UpdateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; }
    public TaskPriority Priority { get; set; }
    public DateTime? DueDate { get; set; }
    public int CategoryId { get; set; }
}