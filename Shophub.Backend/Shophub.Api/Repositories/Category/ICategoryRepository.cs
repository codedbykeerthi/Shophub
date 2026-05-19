using Shophub.Api.Models;

namespace Shophub.Api.Repositories
{
    public interface ICategoryRepository
    {
        Task<int> CreateAsync(CategoryBO category);
        Task<bool> UpdateAsync(int id, CategoryBO category);
        Task<bool> DeleteAsync(int id);
        Task<List<CategoryBO>> GetAllAsync();
        Task<CategoryBO?> GetByIdAsync(int id);
        Task<CategoryBO?> GetByNameAsync(string name);
    }
}