using System;
using Shophub.Api.DTOs.Auth;
using Shophub.Api.Models;
using Shophub.Api.Repositories.User;

namespace Shophub.Api.Services.Auth;

public class AuthService : IAuthService
{
    public readonly IPasswordService _password;
    public readonly IUserRepository _repo;
    public readonly IJwtService _jwt;

    public AuthService(IPasswordService passwordService, IUserRepository repository, IJwtService jwtService)
    {
        _password = passwordService;
        _repo = repository;
        _jwt = jwtService;
    }

    public async Task<AuthResponse> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new BadHttpRequestException("Email is required");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new BadHttpRequestException("Password is required");


        var user = await _repo.GetUserByEmail(request.Email);

        if (user == null)
            throw new BadHttpRequestException("Invalid email or password");

        var validPassword = _password.VerifyPassword(user, user.PasswordHash, request.Password);

        if (!validPassword)
            throw new BadHttpRequestException("Invalid password");

        var token = _jwt.GenerateToken(user);

        return new AuthResponse
        {
            Token = token,
            Success = true,
            Message = "User logged in successfully"
        };
    }

    public async Task<AuthResponse> Register(RegisterRequest request)
    {
        // 1. validation
        if (string.IsNullOrWhiteSpace(request.Firstname))
            throw new Exception("Name is required");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new Exception("Email is required");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new Exception("Password is required");

        // 2. Check existing user
        var isEmailAlreadyExists = await _repo.GetUserByEmail(request.Email);

        if (isEmailAlreadyExists != null)
            throw new Exception("Email already exists");

        // 3. Hash password
        var user = new UserBO
        {
            Firstname = request.Firstname,
            Lastname = request.Lastname,
            Email = request.Email
        };

        user.PasswordHash = _password.HashPassword(user, request.Password);
        user.RoleId = 1;

        // 4. Save user
        var result = await _repo.CreateUser(user);

        if (result <= 0)
            throw new Exception("-----");

        // 5. Generate token
        var token = _jwt.GenerateToken(user);

        return new AuthResponse
        {
            Token = token,
            Success = true,
            Message = "User registered in successfully"
        };
    }
}
