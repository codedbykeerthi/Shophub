using System;
using Shophub.Api.Models;

namespace Shophub.Api.Repositories.User;

public interface IUserRepository
{
    Task<int> CreateUser(UserBO user);
    Task<UserBO?> GetUserByEmail(string email);
}
