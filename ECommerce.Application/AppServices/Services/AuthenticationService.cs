using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOs.Identity;

namespace ECommerce.Application.AppServices.Services
{
    
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IIdentityService _identityService;
        private readonly ITokenService _tokenService;

        public AuthenticationService(IIdentityService identityService, ITokenService tokenService)
        {
            _identityService = identityService;
            _tokenService = tokenService;
        }

        public async Task<Result<bool>> CheckEmailExistsAsync(string email, CancellationToken ct = default)
        {
            return await _identityService.EmailExistsAsync(email, ct);
        }

        public async Task<Result<UserDto>> GetCurrentUserAsync(string email, CancellationToken ct = default)
        {
            var userRes = await _identityService.FindUserByEmailAsync(email, ct);
            var user = userRes.Data;
            var rolesRes = await _identityService.GetUserRolesAsync(user.Email, ct);
            if (!rolesRes.IsSuccess)
                return Result<UserDto>.Fail(rolesRes.Errors);
            
            var roles = rolesRes.Data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.UserName , roles, ct);
            return new UserDto()
            {
                Email = user.Email,
                DisplayName = user.DisplayName,
                Token = token
            };
            
        }

        public async Task<Result<AddressDto>> GetUserAddressAsync(string email, CancellationToken ct = default)
        {
            return await _identityService.GetUserAddressByEmailAsync(email, ct);
        }
    
        public async Task<Result<UserDto>> LoginAsync(LoginDto loginDto, CancellationToken ct = default)
        {
            var userRes = await _identityService.FindUserByEmailAsync(loginDto.Email, ct);
            if (!userRes.IsSuccess)
                return Result<UserDto>.Fail(userRes.Errors);

            var passwordRes = await _identityService.CheckPasswordAsync(loginDto.Email, loginDto.Password, ct);
            if (!passwordRes.IsSuccess)
                return Result<UserDto>.Fail(passwordRes.Errors);

            if (!passwordRes.Data)
                return Result<UserDto>.Fail(Error.Unauthorized("Invalid Email or Password", "The provided password is incorrect."));

            
            var user = userRes.Data;
            var rolesRes = await _identityService.GetUserRolesAsync(user.Email, ct);
            if (!rolesRes.IsSuccess)
                return Result<UserDto>.Fail(rolesRes.Errors);
            
            var roles = rolesRes.Data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.DisplayName, roles, ct);
            return new UserDto()
            {
                Email = loginDto.Email,
                DisplayName = userRes.Data.DisplayName,
                Token = token
            };
        }

        public async Task<Result<UserDto>> RegisterAsync(RegisterDto registerDto, CancellationToken ct = default)
        {
            var userRes = await _identityService.CreateUserAsync(registerDto, ct);
            if (!userRes.IsSuccess)
                return Result<UserDto>.Fail(userRes.Errors);

            
            var user = userRes.Data;
            var rolesRes = await _identityService.GetUserRolesAsync(user.Email, ct);
            if (!rolesRes.IsSuccess)
                return Result<UserDto>.Fail(rolesRes.Errors);
            
            var roles = rolesRes.Data;
            var token = _tokenService.CreateToken(user.Id, user.Email, user.DisplayName, roles, ct);
            return new UserDto()
            {
                Email = userRes.Data.Email,
                DisplayName = userRes.Data.DisplayName,
                Token = token
            };
        }

        public async Task<Result<AddressDto>> UpdateUserAddressAsync(string email, AddressDto addressDto, CancellationToken ct = default)
        {
            return await _identityService.UpdateOrInsertAddressByEmailAsync(email, addressDto, ct);
        }
    }
}