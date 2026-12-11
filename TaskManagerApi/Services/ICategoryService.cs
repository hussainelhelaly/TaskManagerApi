using TaskManagerApi.DTOs.Requests;
using TaskManagerApi.DTOs.Responses;

namespace TaskManagerApi.Services;

public interface ICategoryService
{
    Task<List<CategoryResponse>> GetMyCategoriesAsync(int userId);
    Task<ServiceResult<CategoryResponse>> GetByIdAsync(int id, int userId);
    Task<ServiceResult<CategoryResponse>> CreateAsync(CreateCategoryRequest request, int userId);
    Task<ServiceResult<CategoryResponse>> UpdateAsync(int id, UpdateCategoryRequest request, int userId);
    Task<ServiceResult> DeleteAsync(int id, int userId);
}