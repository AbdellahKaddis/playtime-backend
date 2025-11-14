using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Entities.Models
{
    public class User : IdentityUser
    {
        [Required(ErrorMessage = "FullName is a required field.")]
        [MaxLength(150, ErrorMessage = "Maximum length for the fullname is 150 characters.")]
        public string? FullName { get; set; }

        [RegularExpression(@"^(06|07|05)\d{8}$", 
            ErrorMessage = "Phone number must start with 06 or 07 and contain 10 digits.")]
        override public string? PhoneNumber {  get; set; }
        public User()
        {
            UserName = Email;
        }
    }

}
