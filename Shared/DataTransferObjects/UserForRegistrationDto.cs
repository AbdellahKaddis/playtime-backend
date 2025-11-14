using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DataTransferObjects
{
    public record UserForRegistrationDto
    {
        [Required(ErrorMessage = "FullName is a required field.")]
        [MaxLength(150, ErrorMessage = "Maximum length for the fullname is 150 characters.")]
        public string? FullName { get; init; }

        [Required(ErrorMessage = "Email is a required field.")]
        [EmailAddress]
        public string? Email { get; init; }

        [RegularExpression(@"^(06|07)\d{8}$",
            ErrorMessage = "Phone number must start with 06 or 07 and contain 10 digits.")]
        public string? PhoneNumber { get; init; }
        public string? Password { get; init; }
        [Required(ErrorMessage = "Role is a required field.")]
        public string Role { get; init; }

    }

}
