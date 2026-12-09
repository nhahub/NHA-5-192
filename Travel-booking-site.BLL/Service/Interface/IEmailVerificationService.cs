
namespace Travel_booking_site.BLL.Service.Interface
{
    public interface IEmailVerificationService
    {
        Task SendEmailConfirmationAsync(User user);
        Task<IdentityResult> ConfirmEmailAsync(string userId, string token);
        Task SendEmailResetPasswordAsync(User user);


    }
}
