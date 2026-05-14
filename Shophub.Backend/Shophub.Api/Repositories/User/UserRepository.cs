using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Shophub.Api.Infrastructure;
using Shophub.Api.Models;

namespace Shophub.Api.Repositories.User;

public class UserRepository : IUserRepository
{

    public readonly DbConnectionFactory _dbConnection;

    public UserRepository(DbConnectionFactory dbConnectionFactory)
    {
        _dbConnection = dbConnectionFactory;
    }

    public async Task<int> CreateUser(UserBO user)
    {
        using var conn = _dbConnection.CreateConnection();
        await conn.OpenAsync();

        var query = @"INSERT INTO Users 
                    (Firstname, Lastname, Email, PasswordHash, RoleId) 
                    OUTPUT INSERTED.UserId
                    VALUES (@Firstname, @Lastname, @Email, @PasswordHash, @RoleId)";

        using var cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Firstname", user.Firstname);
        cmd.Parameters.AddWithValue("@Lastname", user.Lastname);
        cmd.Parameters.Add("@Email", SqlDbType.NVarChar).Value = user.Email;
        cmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar).Value = user.PasswordHash;
        cmd.Parameters.Add("@RoleId", SqlDbType.Int).Value = user.RoleId;

        var result = await cmd.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<UserBO?> GetUserByEmail(string email)
    {
        using var conn = _dbConnection.CreateConnection();
        await conn.OpenAsync();

        var query = @"SELECT UserId, Firstname, Lastname, Email, PasswordHash 
                    FROM Users 
                    WHERE Email = @Email";

        using var cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Email", email);

        var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new UserBO
            {
                Id = reader.GetInt32(0),
                Firstname = reader.GetString(1),
                Lastname = reader.GetString(2),
                Email = reader.GetString(3),
                PasswordHash = reader.GetString(4)
            };
        }

        return null;
    }
}
