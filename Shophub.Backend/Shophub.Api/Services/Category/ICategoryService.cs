using Shophub.Api.DTOs.Category;

namespace Shophub.Api.Services.Category;

public interface ICategoryService
{
    Task<int> CreateAsync(CategoryRequest request);
    Task<bool> UpdateAsync(int id, CategoryRequest request);
    Task<bool> DeleteAsync(int id);
    Task<CategoryListResponse> GetAllAsync();
    Task<CategoryListResponse> GetByParentIdAsync(int parentId);
    Task<CategoryResponse> GetByIdAsync(int id);
    Task<CategoryResponse> GetByNameAsync(string name);

    //Search
    
}