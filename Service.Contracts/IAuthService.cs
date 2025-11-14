
using Microsoft.AspNetCore.Identity;
using Shared.DataTransferObjects;

namespace Service.Contracts
{
    public interface IAuthService
    {
        Task<IdentityResult> RegisterUser(UserForRegistrationDto userForRegistration);
        Task<bool> ValidateUser(UserForAuthenticationDto userForAuth);
        Task<string> CreateToken();
        Task<bool> CheckEmailExistsAsync(string email);
        Task VerifyEmail(EmailDto dto);
        Task ConfirmVerification(ConfirmVerificationDto dto);
        Task ForgotPassword(EmailDto dto);
        Task<IdentityResult> ResetPassword(ResetPasswordDto dto);
    }
}
