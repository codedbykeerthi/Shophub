using System.Data;
using System.Data.Common;
using Dapper;
using Shophub.Api.Common;
using Shophub.Api.Infrastructure;
using Shophub.Api.Models;

namespace Shophub.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly DbConnectionFactory _connection;

    public ProductRepository(DbConnectionFactory dbConnection)
    {
        _connection = dbConnection;
    }

    public async Task<int> CreateAsync(ProductBO product)
    {
        using var conn = _connection.CreateConnection();
        var parameter = new
        {
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId
        };

        var id = await conn.ExecuteScalarAsync<int>("sp_Product_Create", parameter, commandType: CommandType.StoredProcedure);

        return id;
    }

    public async Task<bool> DeleteAsync(int Id)
    {
        using var conn = _connection.CreateConnection();
        var result = await conn.ExecuteScalarAsync<int>("sp_Product_Delete",
                                                        new { Id = Id },
                                                        commandType: CommandType.StoredProcedure);
        return result > 0;
    }

    public async Task<PagedResult<ProductBO>> GetAllAsync(int page, int pageSize, int? categoryId)
    {
        using var conn = _connection.CreateConnection();
        using var multi = await conn.QueryMultipleAsync("sp_Product_GetAll",
                                                        new { Page = page, PageSize = pageSize, CategoryId = categoryId },
                                                        commandType: CommandType.StoredProcedure);

        // 1️⃣ Read products
        var productsRaw = await multi.ReadAsync<dynamic>();
        var items = productsRaw.Select(p => new ProductBO
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            Price = p.Price,
            CategoryId = p.CategoryId,

            Category = new CategoryBO
            {
                Id = p.CategoryId,
                Name = p.CategoryName
            }

        }).ToList();

        // 2️⃣ Read total count
        var totalCount = await multi.ReadFirstAsync<int>();

        return new PagedResult<ProductBO>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<ProductBO?> GetByIdAsync(int Id)
    {
        using var conn = _connection.CreateConnection();
        using var multi = await conn.QueryMultipleAsync("sp_Product_GetById", new { Id = Id }, commandType: CommandType.StoredProcedure);

        // 1️⃣ Read Product + Category
        var product = await multi.ReadSingleOrDefaultAsync<dynamic>();

        if (product == null)
            return null;

        var result = new ProductBO
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId,

            Category = new CategoryBO
            {
                Id = product.Category_Id,
                Name = product.Category_Name
            }
        };

        return result;
    }

    public async Task<bool> UpdateAsync(ProductBO product)
    {
        using var conn = _connection.CreateConnection();

        var parameter = new
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            CategoryId = product.CategoryId
        };

        var result = await conn.ExecuteScalarAsync<int>("sp_Product_Update", parameter, commandType: CommandType.StoredProcedure);
        return result > 0;
    }
}