using TaskManagerApi.Entities.Enums;

namespace TaskManagerApi.DTOs.Responses;

public class TaskStatusReportItem
{
    public TaskItemStatus Status { get; set; }
    public int Count { get; set; }
}