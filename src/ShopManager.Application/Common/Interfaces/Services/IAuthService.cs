using ErrorOr;
using ShopManager.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopManager.Application.Common.Interfaces.Services
{
    public interface IAuthService
    {
        Task<ErrorOr<AuthResponse>> LoginAsync(UserLoginDto userDto);
        Task<ErrorOr<string>> RegisterAsync(UserRegisterDto userDto);
    }
}
