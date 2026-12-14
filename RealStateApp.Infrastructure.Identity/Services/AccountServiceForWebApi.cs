using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using RealStateApp.Core.Application.Dtos.Account;
using RealStateApp.Core.Application.Dtos.Agent;
using RealStateApp.Core.Application.Exceptions;
using RealStateApp.Core.Application.Features.Properties.Queries.GetAllProperties;
using RealStateApp.Core.Application.Helpers;
using RealStateApp.Core.Application.Interfaces.Repositories;
using RealStateApp.Core.Application.Interfaces.Services;
using RealStateApp.Core.Application.Interfaces.Services.Account;
using RealStateApp.Core.Application.Interfaces.Services.Email;
using RealStateApp.Core.Application.Services;

using RealStateApp.Infrastructure.Identity.Entities;
using StockApp.Core.Domain.Settings;
using System.IdentityModel.Tokens.Jwt;
using System.Net;

namespace RealStateApp.Infrastructure.Identity.Services
{
    public class AccountServiceForWebApi(
          IPropertyRepository propertyRepository,
          UserManager<ApplicationUser> userManager,
          SignInManager<ApplicationUser> signInManager,          
          IEmailService emailService,
          IMapper mapper,
          IImageManagerService imageManagerService,
          IOptions<JWTSettings> jwtSettings
            ) : BaseAccountService(propertyRepository, userManager, emailService, imageManagerService, jwtSettings, mapper), IWebApiAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IImageManagerService _imageManagerService = imageManagerService;

        public async Task<AuthenticationResponse> AuthenticateAsync(AuthenticationRequest request)
        {
            AuthenticationResponse response = new();

            // Same error for an unknown email and a wrong password, so login doesn't reveal which emails exist.
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                throw new ApiException("Invalid email or password", (int)HttpStatusCode.BadRequest);
            }
            if (!user.EmailConfirmed)
            {
                throw new ApiException("This account is not active yet. Confirm your email or wait for an administrator to activate it.", (int)HttpStatusCode.Forbidden);
            }

            JwtSecurityToken jwtSecurityToken = await GenerateJWToken(user);

            response.Id = user.Id;
            response.FirstName = user.FirstName;
            response.LastName = user.LastName;
            response.Cedula = user.Cedula;
            response.PhoneNumber = user.PhoneNumber;
            response.Email = user.Email;
            response.UserName = user.UserName;
            response.ProfilePicture = string.IsNullOrEmpty(user.ProfilePicture)
                ? null
                : _imageManagerService.GetBlobUriWithSasAsync("users", user.ProfilePicture);

            var rolesList = await _userManager.GetRolesAsync(user).ConfigureAwait(false);

            response.Roles = rolesList.ToList();
            response.IsVerified = user.EmailConfirmed;
            response.JWToken = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            var refreshToken = GenerateRefreshToken();
            response.RefreshToken = refreshToken.Token;

            return response;
        }

        public async Task<string> GetCustomerNameAsync(string userId)
        {
            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new ApiException($"User with ID {userId} not found", (int)HttpStatusCode.NotFound);
            }
            return user.FirstName + ' ' + user.LastName;
        }

        public async Task<Dictionary<string,string>> GetCustomersNamesAsync(List<string> customerIds)
        {
            var users = await _userManager.Users
                .Where(u => customerIds.Contains(u.Id))
                .Select(user => new { user.Id, user.FirstName, user.LastName })
                .ToListAsync();

            var customerNames = users.ToDictionary(u => u.Id, u=> u.FirstName + " " + u.LastName);

            return customerNames;
        }

        public override async Task<RegisterResponse> RegisterUserAsync(RegisterRequest request, string origin, string userRole)
        {
            var response = await base.RegisterUserAsync(request, origin, userRole);

            if (response.HasError)
            {
                throw new ApiException(response.Error,response.ErrorCode ?? (int)HttpStatusCode.InternalServerError);
            }

            return response;
        }

        public async Task<AuthenticationResponse> GetUserById(string email, string token)
        {
            var user = await _userManager.FindByIdAsync(email);
            if (user == null)
            {
                throw new ApiException($"No Accounts registered with {email}", (int)HttpStatusCode.NotFound);
            }
            AuthenticationResponse response = new()
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Cedula = user.Cedula,
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                UserName = user.UserName,
                ProfilePicture = user.ProfilePicture,
                Roles = (await _userManager.GetRolesAsync(user)).ToList(),
                IsVerified = user.EmailConfirmed,
                JWToken = token,
                RefreshToken = GenerateRefreshToken().Token
            };
            return response;
        }

        public async Task<UpdateUserResponse> UpdateUser(UpdateUserApiRequest request, string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                throw new ApiException($"No Accounts registered", (int)HttpStatusCode.NotFound);
            }

            // Check the new password before changing anything (including the profile picture).
            if (!string.IsNullOrEmpty(request.Password))
            {
                var passwordErrors = new List<string>();
                foreach (var validator in _userManager.PasswordValidators)
                {
                    var check = await validator.ValidateAsync(_userManager, user, request.Password);
                    passwordErrors.AddRange(check.Errors.Select(e => e.Description));
                }
                if (passwordErrors.Count > 0)
                {
                    throw new ApiException(string.Join(" | ", passwordErrors), (int)HttpStatusCode.BadRequest);
                }
            }

            if (user.FirstName != request.FirstName)
                user.FirstName = request.FirstName;

            if (user.LastName != request.LastName)
                user.LastName = request.LastName;

            if (user.PhoneNumber != request.PhoneNumber)
                user.PhoneNumber = request.PhoneNumber;

            if (user.Email != request.Email) user.Email = request.Email;

            if (request.ProfilePicture != null)
            {
                var newProfilePicture = await _imageManagerService.UploadFileAsync(request.ProfilePicture, "users");
                if (user.ProfilePicture is not null)
                    await _imageManagerService.DeleteAsync(user.ProfilePicture);

                user.ProfilePicture = newProfilePicture;
            }

            if (!string.IsNullOrEmpty(request.Password))
            {
                // Already validated above; change it in one step so the account is never left without a password.
                var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
                var passwordResult = await _userManager.ResetPasswordAsync(user, resetToken, request.Password);
                if (!passwordResult.Succeeded)
                {
                    throw new ApiException("Error changing the password", (int)HttpStatusCode.InternalServerError);
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                throw new ApiException($"Error updating user", (int)HttpStatusCode.InternalServerError);
            }

            return user.ToDto();
        }
    }
}