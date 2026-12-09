using System;
using System.Collections.Generic;
using System.Text;

namespace ShopManager.Application.DTOs.Auth
{
    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpirationTime { get; set; }
    }
}
