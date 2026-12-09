using Azure.Core;
using ErrorOr;
using Microsoft.AspNetCore.Identity;
using ShopManager.Application.Common.Interfaces.Services;
using ShopManager.Application.DTOs.Auth;
using ShopManager.Application.Models;
using ShopManager.Infrastructure.Identity;

namespace ShopManager.Infrastructure.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ITokenService _tokenService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthService(UserManager<ApplicationUser> userManager,
                           ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<ErrorOr<AuthResponse>> LoginAsync(UserLoginDto userDto)
        {
            //Find user by email & validate password
            var user = await _userManager.FindByEmailAsync(userDto.Email);
            if (user == null)
            {
                return Error.Unauthorized("InvalidCredentials", "Invalid credentials.");
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(user, userDto.Password);
            if (!isPasswordValid)
            {
                return Error.Unauthorized("InvalidCredentials", "Invalid credentials.");
            }

            var roles = await _userManager.GetRolesAsync(user);

            TokenUser tokenUser = new TokenUser
            {
                Id = user.Id,
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName
            };

            //Generate token
            var (token, expiresAt) = _tokenService.CreateToken(tokenUser, roles);

            AuthResponse authResponse = new AuthResponse
            {
                Token = token,
                ExpirationTime = expiresAt
            };
            return authResponse;
        }

        public async Task<ErrorOr<string>> RegisterAsync(UserRegisterDto userDto)
        {
            //Check if user already exists
            if (await _userManager.FindByEmailAsync(userDto.Email) != null)
            {
                return Error.Conflict("UserAlreadyExists", "A user with this email already exists.");
            }

            var user = new ApplicationUser
            {
                UserName = userDto.Email,
                Email = userDto.Email,
                FirstName = userDto.FirstName,
                LastName = userDto.LastName
            };

            //Create user
            var result = await _userManager.CreateAsync(user, userDto.Password);
            //If the creation failed, return an error with the details of the failure
            if (!result.Succeeded)
            {
                return Error.Failure("RegistrationFailed", $"Errors occurred: {string.Join("; ", result.Errors.Select(e => e.Description))}");
            }

            //Assign the default role to the user
            await _userManager.AddToRoleAsync(user, Roles.User);

            return $"User '{userDto.Email}' registered successfully.";
        }
    }
}
