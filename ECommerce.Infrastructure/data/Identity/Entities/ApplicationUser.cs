using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.data.Identity.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; } = default!;
        public string? LastName { get; set; } = default!;
        public string DisplayName {get; set;} = default!;

        public Address UserAddress {get; set;}
    }
}