using ShopManager.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopManager.Application.Common.Interfaces.Services
{
    public interface ITokenService
    {
        public (string token, DateTime expiresAt) CreateToken(TokenUser user, IEnumerable<string> roles);
    }
}
