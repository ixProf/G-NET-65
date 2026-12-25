using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.DTOs.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
    
        [HttpPost("login")]
        public async Task<ActionResult<UserDto>> Login( LoginDto loginDto, CancellationToken ct = default)
        => ToActionResult(await _authenticationService.LoginAsync(loginDto)); 

        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto, CancellationToken ct = default)
        => ToActionResult(await _authenticationService.RegisterAsync(registerDto,ct));

        // Check Email Exist
        [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmailExists([FromQuery] string email, CancellationToken ct = default)
        {
            var result = await _authenticationService.CheckEmailExistsAsync(email, ct);
            return ToActionResult(result);
        }
        // Get Current User
        [HttpGet("currentUser")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetCurrentUser([FromQuery] string email, CancellationToken ct = default)
        {
            var emailClaim = User.Claims.FirstOrDefault(c => c.Type == "email")?.Value;
            if (emailClaim == null)
            {
                return Unauthorized();
            }
            var result = await _authenticationService.GetCurrentUserAsync(email, ct);
            return ToActionResult(result);
        }

        [HttpGet("address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> GetUserAddress([FromQuery] string email, CancellationToken ct = default)
        {
            
            var result = await _authenticationService.GetUserAddressAsync(GetEmailFromToken(), ct);
            return ToActionResult(result);
        }
        [HttpPut("address")]
        [Authorize]
        public async Task<ActionResult<AddressDto>> UpdateUserAddress([FromQuery] string email, AddressDto addressDto, CancellationToken ct = default)
        {
            var result = await _authenticationService.UpdateUserAddressAsync(GetEmailFromToken(), addressDto, ct);
            return ToActionResult(result);
        }
    }
}