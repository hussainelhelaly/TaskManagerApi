using TaskManagerApi.DTOs.Requests;
using TaskManagerApi.DTOs.Responses;
using TaskManagerApi.Entities;
using TaskManagerApi.Repositories;

namespace TaskManagerApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<List<CategoryResponse>> GetMyCategoriesAsync(int userId)
    {
        var categories = await _categoryRepository.GetByUserIdAsync(userId);
        return categories.Select(ToResponse).ToList();
    }

    public async Task<ServiceResult<CategoryResponse>> GetByIdAsync(int id, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
            return ServiceResult<CategoryResponse>.Fail(ResultStatus.NotFound, "Category not found.");

        if (category.UserId != userId)
            return ServiceResult<CategoryResponse>.Fail(ResultStatus.Forbidden, "You do not own this category.");

        return ServiceResult<CategoryResponse>.Ok(ToResponse(category));
    }

    public async Task<ServiceResult<CategoryResponse>> CreateAsync(CreateCategoryRequest request, int userId)
    {
        var name = request.Name.Trim();

        if (await _categoryRepository.NameExistsAsync(userId, name))
            return ServiceResult<CategoryResponse>.Fail(ResultStatus.BadRequest, "You already have a category with this name.");

        var category = new Category { Name = name, UserId = userId };
        await _categoryRepository.AddAsync(category);

        return ServiceResult<CategoryResponse>.Ok(ToResponse(category));
    }

    public async Task<ServiceResult<CategoryResponse>> UpdateAsync(int id, UpdateCategoryRequest request, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
            return ServiceResult<CategoryResponse>.Fail(ResultStatus.NotFound, "Category not found.");

        if (category.UserId != userId)
            return ServiceResult<CategoryResponse>.Fail(ResultStatus.Forbidden, "You do not own this category.");

        var name = request.Name.Trim();

        if (await _categoryRepository.NameExistsAsync(userId, name, excludeId: id))
            return ServiceResult<CategoryResponse>.Fail(ResultStatus.BadRequest, "You already have a category with this name.");

        category.Name = name;
        await _categoryRepository.UpdateAsync(category);

        return ServiceResult<CategoryResponse>.Ok(ToResponse(category));
    }

    public async Task<ServiceResult> DeleteAsync(int id, int userId)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category is null)
            return ServiceResult.Fail(ResultStatus.NotFound, "Category not found.");

        if (category.UserId != userId)
            return ServiceResult.Fail(ResultStatus.Forbidden, "You do not own this category.");

        if (await _categoryRepository.HasTasksAsync(id))
            return ServiceResult.Fail(ResultStatus.BadRequest, "Cannot delete a category that still has tasks.");

        await _categoryRepository.DeleteAsync(category);
        return ServiceResult.Ok();
    }

    private static CategoryResponse ToResponse(Category category) => new()
    {
        Id = category.Id,
        Name = category.Name
    };
}