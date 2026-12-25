using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ECommerce.Application.DTOs.Identity
{
    public class RegisterDto
    {
        [Required, EmailAddress]
        public string Email {get; set;} = default!;
        [Required]
        public string Password {get; set;} = default!;
        [Required]
        public string Username {get; set;} = default!;
        [Required]
        public string DisplayName {get; set;} = default!;

        public string? PhoneNumber {get; set;}
    }
}