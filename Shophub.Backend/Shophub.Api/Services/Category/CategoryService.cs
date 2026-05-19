using Shophub.Api.DTOs.Category;
using Shophub.Api.Infrastructure;
using Shophub.Api.Models;
using Shophub.Api.Repositories;

namespace Shophub.Api.Services.Category;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> CreateAsync(CategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Name is required");

        if (request.Name.Length > 150)
            throw new ArgumentException("Category name too long");


        // 2. Duplicate Check
        var isExists = await _repository.GetByNameAsync(request.Name);

        if (isExists != null)
            throw new ArgumentException("Category already exists");

        var newCategory = new CategoryBO
        {
            Name = request.Name,
            Description = request.Description
        };

        return await _repository.CreateAsync(newCategory);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid category id");

        return await _repository.DeleteAsync(id);
    }

    public async Task<CategoryListResponse> GetAllAsync()
    {
        var data = await _repository.GetAllAsync();

        if (data == null || !data.Any())
        {
            return new CategoryListResponse
            {
                Success = true,
                Message = "No categories found",
                Data = new List<CategoryResponse>()
            };
        }
        var list = data.Select(x => new CategoryResponse
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            IsActive = x.IsActive
        }).ToList();

        return new CategoryListResponse
        {
            Success = true,
            Message = "Fetched successfully",
            Data = list
        };
    }

    public async Task<CategoryResponse> GetByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid category id");

        var category = await _repository.GetByIdAsync(id);

        if (category == null)
            throw new ArgumentException("Category not found");

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
    }

    public async Task<CategoryResponse> GetByNameAsync(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required");

        var category = await _repository.GetByNameAsync(name);

        if (category == null)
            throw new ArgumentException("Category not found");

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        };
    }

    public async Task<bool> UpdateAsync(int id, CategoryRequest request)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid category id");

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Name is required");

        var isCategoryToUpdate = await _repository.GetByIdAsync(id);

        if (isCategoryToUpdate == null)
            throw new ArgumentException("Category id not found");

        var categoryReqToBO = new CategoryBO
        {
            Id = id,
            Name = request.Name,
            Description = request.Description
        };

        return await _repository.UpdateAsync(id, categoryReqToBO);
    }
}
