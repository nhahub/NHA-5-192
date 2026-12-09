

namespace Travel_booking_site.BLL.Service.Interface
{
    public interface IUserService
    {
        Task<IdentityResult> ConfirmEmailAsync(string userId, string token);

        Task<IdentityResult> RegisterEmployeeAsync(RegisterUserVM model, string createdBy);
        Task<SignInResult> LoginAsync(string Email, string password);
        Task LogoutAsync();
        // Add Google
        Task<AuthenticationProperties> GetGoogleLoginPropertiesAsync(string redirectUrl);
        Task<User> HandleGoogleLoginCallbackAsync(string? id);

        Task<bool> SetPasswordAsync(User user, string newPassword);

        Task<IdentityResult> ForgotPassword(ForgotPasswordVM model);
        Task<IdentityResult> ResetPassword(ResetPasswordVM model);
        Task<bool> UpdateProfileAsync(EditProfileVM model);

        Task<ProfileVM> Profile();


        Task<bool> AssignRoleAsync(string userId, string role);
        Task<bool> AssignClaimAsync(string userId, string type, string value);
    }
}
