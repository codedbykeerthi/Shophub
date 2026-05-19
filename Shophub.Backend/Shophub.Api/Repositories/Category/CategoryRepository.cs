using Dapper;
using Shophub.Api.Infrastructure;
using Shophub.Api.Models;

namespace Shophub.Api.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DbConnectionFactory _connection;
        public CategoryRepository(DbConnectionFactory dbConnection)
        {
            _connection = dbConnection;
        }

        public async Task<int> CreateAsync(CategoryBO category)
        {
            using var conn = _connection.CreateConnection();

            var query = @"INSERT INTO Catgeories (Name, Description) 
                        VALUES (@Name, @Description); 
                        SELECT CAST(SCOPE_IDENTITY() as int)";

            var result = await conn.ExecuteScalarAsync<int>(query, new
            {
                @Name = category.Name,
                @Description = category.Description
            });

            return result;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var conn = _connection.CreateConnection();
            var query = @"DELETE FROM Catgeories WHERE Id = @Id";

            var rows = await conn.ExecuteAsync(query, new { @Id = id });

            return rows > 0;
        }

        public async Task<List<CategoryBO>> GetAllAsync()
        {
            using var conn = _connection.CreateConnection();

            var query = @"SELECT Id, Name, Description, IsActive 
                        FROM Catgeories 
                        WHERE IsActive = 1";
            var result = await conn.QueryAsync<CategoryBO>(query);

            return result.ToList();
        }

        public async Task<CategoryBO?> GetByIdAsync(int id)
        {
            using var conn = _connection.CreateConnection();

            var query = @"SELECT Id, Name, Description, IsActive
                        FROM Catgeories
                        WHERE Id = @Id";

            var result = await conn.QueryFirstOrDefaultAsync<CategoryBO>(query, new
            {
                @Id = id
            });

            return result;
        }

        public async Task<CategoryBO?> GetByNameAsync(string name)
        {
            using var conn = _connection.CreateConnection();

            var query = @"SELECT Id, Name, Description, IsActive
                        FROM Catgeories
                        WHERE Name = @Name";

            var result = await conn.QueryFirstOrDefaultAsync<CategoryBO>(query, new
            {
                @Name = name
            });

            return result;
        }

        public async Task<bool> UpdateAsync(int id, CategoryBO category)
        {
            using var conn = _connection.CreateConnection();
            var query = @"UPDATE Catgeories SET Name = @Name, Description = @Description, UpdatedAt = GETDATE()
                        WHERE IsActive = 1 AND Id = @Id";

            var rows = await conn.ExecuteAsync(query, category);

            return rows > 0;
        }
    }
}