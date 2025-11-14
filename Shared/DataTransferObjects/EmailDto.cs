using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects;
public record EmailDto(
    [Required][RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
    ErrorMessage = "Invalid email format")] string Email);