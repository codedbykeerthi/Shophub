using Shophub.Api.Common;
using Shophub.Api.Models;

namespace Shophub.Api.Repositories;

public interface IProductRepository
{
    Task<PagedResult<ProductBO>> GetAllAsync(int page, int pageSize, int? categoryId);
    Task<ProductBO?> GetByIdAsync(int Id);
    //Task<IEnumerable<ProductBO>> SearchAsync();
    Task<int> CreateAsync(ProductBO product);
    Task<bool> UpdateAsync(ProductBO product);
    Task<bool> DeleteAsync(int Id);
}