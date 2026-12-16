using System.ComponentModel.DataAnnotations;
using TaskManagerApi.Entities.Enums;

namespace TaskManagerApi.DTOs.Requests;

public class TaskQueryParameters
{
    public TaskItemStatus? Status { get; set; }
    public TaskPriority? Priority { get; set; }
    public int? CategoryId { get; set; }

    [Range(1, 100000)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}