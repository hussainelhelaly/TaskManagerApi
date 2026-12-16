using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs.Requests;

public class CreateCategoryRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;
}