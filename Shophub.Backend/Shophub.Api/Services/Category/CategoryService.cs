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

        // Case 1: Child category → validate parent exists
        if (request.ParentCategoryId != null)
        {
            var parent = await _repository.GetByIdAsync(request.ParentCategoryId.Value);

            if (parent == null)
                throw new InvalidOperationException("Parent category not found");
        }

        // 2. Duplicate Check if category is exists under the parent
        var existing = await _repository.GetByNameAndParentAsync(request.Name, request.ParentCategoryId);

        if (existing != null)
            throw new InvalidOperationException("Category already exists under this parent");

        var newCategory = new CategoryBO
        {
            Name = request.Name,
            Description = request.Description,
            ParentCategoryId = request.ParentCategoryId
        };

        return await _repository.CreateAsync(newCategory);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid category id");

        if (await _repository.HasChildrenAsync(id))
            throw new InvalidOperationException("Cannot delete category with children");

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
            ParentCategoryId = x.ParentCategoryId,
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

    public Task<CategoryResponse> GetByNameAsync(string name)
    {
        throw new NotImplementedException();
    }

    public async Task<CategoryListResponse> GetByParentIdAsync(int parentId)
    {
        if (parentId <= 0)
            throw new ArgumentException("Invalid category id");

        var categoryByParent = await _repository.GetByParentIdAsync(parentId);

        if (categoryByParent == null || !categoryByParent.Any())
        {
            return new CategoryListResponse
            {
                Success = true,
                Message = "No categories found",
                Data = new List<CategoryResponse>()
            };
        }

        var categories = categoryByParent.Select(c => new CategoryResponse
        {
            Id = c.Id,
            Name = c.Name,
            ParentCategoryId = c.ParentCategoryId,
            Description = c.Description,
            IsActive = c.IsActive
        }).ToList();

        return new CategoryListResponse
        {
            Success = true,
            Message = "Fetched successfully",
            Data = categories
        };
    }

    // public async Task<CategoryResponse> GetByNameAsync(string name)
    // {
    //     if (string.IsNullOrWhiteSpace(name))
    //         throw new ArgumentException("Name is required");

    //     var category = await _repository.GetByNameAndParentAsync(name);

    //     if (category == null)
    //         throw new ArgumentException("Category not found");

    //     return new CategoryResponse
    //     {
    //         Id = category.Id,
    //         Name = category.Name,
    //         Description = category.Description
    //     };
    // }

    public async Task<bool> UpdateAsync(int id, CategoryRequest request)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid category id");

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Name is required");

        var existingCategory = await _repository.GetByIdAsync(id);

        if (existingCategory == null)
            throw new KeyNotFoundException("Category id not found");

        // Prevent self-parent
        if (request.ParentCategoryId == id)
            throw new InvalidOperationException("Category cannot be its own parent");

        // Child category → validate parent exists
        if (request.ParentCategoryId != null)
        {
            var parent = await _repository.GetByIdAsync(request.ParentCategoryId.Value);

            if (parent == null)
                throw new InvalidOperationException("Parent category not found");
        }

        // Duplicate check (correct)
        var duplicate = await _repository.GetByNameAndParentAsync(request.Name, request.ParentCategoryId);
        if (duplicate != null && duplicate.Id != id) // Allow same record, prevent duplicate under same parent
            throw new InvalidOperationException("Category already exists under this parent");

        var category = new CategoryBO
        {
            Id = id,
            Name = request.Name,
            Description = request.Description,
            ParentCategoryId = request.ParentCategoryId
        };

        return await _repository.UpdateAsync(id, category);
    }
}
