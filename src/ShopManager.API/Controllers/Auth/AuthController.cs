using Microsoft.AspNetCore.Mvc;
using ShopManager.Application.Common.Interfaces.Services;
using ShopManager.Application.DTOs.Auth;

namespace ShopManager.API.Controllers.Auth
{
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> LoginAsync([FromBody] UserLoginDto userDto)
        {
            var result = await _authService.LoginAsync(userDto);

            return result.Match(
                authResponse => Ok(authResponse),
                errors => HandleErrors(errors));
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegisterAsync([FromBody] UserRegisterDto userDto)
        {
            var result = await _authService.RegisterAsync(userDto);

            return result.Match(
                successMessage => Ok(new { Message = successMessage }),
                errors => HandleErrors(errors));
        }
    }
}
