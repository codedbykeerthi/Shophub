using System;
using Shophub.Api.DTOs;
using Shophub.Api.DTOs.Auth;

namespace Shophub.Api.Services.Auth;

public interface IAuthService
{
    Task<AuthResponse> Register(RegisterRequest request);
    Task<AuthResponse> Login(LoginRequest request);
}
