using System;
using Microsoft.AspNetCore.Identity;
using Shophub.Api.Models;

namespace Shophub.Api.Services;

public interface IPasswordService
{
    string HashPassword(UserBO user, string Password);
    bool VerifyPassword(UserBO user, string hashedPassword, string password);
}

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<UserBO> _passwordHasher = new();

    public string HashPassword(UserBO user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool VerifyPassword(UserBO user, string hashedPassword, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(user, hashedPassword, password);
        return result == PasswordVerificationResult.Success;
    }
}
