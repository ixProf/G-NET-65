using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

namespace ECommerce.Application.AppServices.Contracts
{
    public interface ITokenService
    {
        public string CreateToken(string userId, string email, string displayName, IReadOnlyList<string> roles, CancellationToken ct = default);
    }
}