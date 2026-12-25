using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using System.Threading.Tasks;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Identity;
using ECommerce.Infrastructure.data.Identity.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Services
{
    public class IdentityService : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        public IdentityService(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        public async Task<Result<bool>> CheckPasswordAsync(string email, string password, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<bool>.Fail(Error.NotFound($"User not found. User with this email: {email} was not found."));
            else
            {
                var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
                return isPasswordValid ? Result<bool>.Ok(true) : Result<bool>.Fail(Error.Failure("InvalidPassword", "The provided password is incorrect."));
            }
        }

        public async Task<Result<IdentityUserResult>> CreateUserAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var user = new ApplicationUser
            {
                UserName = registerDto.Username,
                Email = registerDto.Email,
                DisplayName = registerDto.DisplayName,
                PhoneNumber = registerDto.PhoneNumber,
                FirstName = registerDto.DisplayName.Split(' ')[0],
                LastName = registerDto.DisplayName.Split(' ').Length > 1 ? registerDto.DisplayName.Split(' ')[1] : string.Empty

            };

            var result = await _userManager.CreateAsync(user, registerDto.Password);

            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => Error.Failure(e.Code, e.Description)).ToList();
                return Result<IdentityUserResult>.Fail(errors);
            }

            return Result<IdentityUserResult>.Ok(new IdentityUserResult(
                user.Id,
                user.DisplayName,
                user.Email,
                user.UserName ?? user.Email));
        }

        public Task<Result<bool>> EmailExistsAsync(string email, CancellationToken ct = default)
        {
            var user = _userManager.FindByEmailAsync(email).Result;
            if (user == null)
                return Task.FromResult(Result<bool>.Ok(false));
            else
                return Task.FromResult(Result<bool>.Ok(true));
        }

        public async Task<Result<IdentityUserResult>> FindUserByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<IdentityUserResult>.Fail(Error.NotFound($"User not found. User with this email: {email} was not found."));
            else
                return Result<IdentityUserResult>.Ok(new IdentityUserResult(
                    user.Id,
                    user.DisplayName,
                    email,
                    user.UserName ?? email));
        }

        public async Task<Result<AddressDto>> GetUserAddressByEmailAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(u => u.UserAddress).FirstOrDefaultAsync(u => u.Email == email, ct);

           if(user?.UserAddress == null)
                return Result<AddressDto>.Fail(Error.NotFound($"Address not found for user with email: {email}."));

            var address = user.UserAddress;
            return Result<AddressDto>.Ok(new AddressDto
            {
                City = address.City,
                Street = address.Street,
                Country = address.Country,
                FirstName = address.FirstName,
                LastName = address.LastName
            });
            
        }

        public async Task<Result<IReadOnlyList<string>>> GetUserRolesAsync(string email, CancellationToken ct = default)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return Result<IReadOnlyList<string>>.Fail(Error.NotFound($"User not found. User with this email: {email} was not found."));
            else
            {
                var roles = await _userManager.GetRolesAsync(user);
                return Result<IReadOnlyList<string>>.Ok(roles.ToList());
            }
        }

        public async Task<Result<AddressDto>> UpdateOrInsertAddressByEmailAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            var user = await _userManager.Users.Include(u => u.UserAddress).FirstOrDefaultAsync(u => u.Email == email, ct);
            if(user?.UserAddress == null)
            {
                // Create new address
                user.UserAddress = new Address()
                {
                    City = addressDto.City,
                    Street = addressDto.Street,
                    Country = addressDto.Country,
                    FirstName = addressDto.FirstName,
                    LastName = addressDto.LastName
                };
            }
            else
            {
                // Update existing address
                user.UserAddress.City = addressDto.City;
                user.UserAddress.Street = addressDto.Street;
                user.UserAddress.Country = addressDto.Country;
                user.UserAddress.FirstName = addressDto.FirstName;
                user.UserAddress.LastName = addressDto.LastName;
            }
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => Error.Failure(e.Code, e.Description)).ToList();
                return Result<AddressDto>.Fail(errors);
            }
            return Result<AddressDto>.Ok(new AddressDto
            {
                City = user.UserAddress.City,
                Street = user.UserAddress.Street,
                Country = user.UserAddress.Country,
                FirstName = user.UserAddress.FirstName,
                LastName = user.UserAddress.LastName
            });
        }
    }
}