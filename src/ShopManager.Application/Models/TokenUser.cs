using System;
using System.Collections.Generic;
using System.Text;

namespace ShopManager.Application.Models
{
    public class TokenUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
    }
}
