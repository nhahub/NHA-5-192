
namespace Travel_booking_site.BLL.Service.Implementation
{
    public class EmailVerificationService : IEmailVerificationService
    {
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<EmailVerificationService> _logger;

        public EmailVerificationService(UserManager<User> userManager, IEmailService emailService, IHttpContextAccessor httpContextAccessor, ILogger<EmailVerificationService> logger)
        {
            _userManager = userManager;
            _emailService = emailService;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public Task<IdentityResult> ConfirmEmailAsync(string userId, string token)
        {
            throw new NotImplementedException();
        }

        public async Task SendEmailConfirmationAsync(User user)
        {
            _logger.LogInformation("Sending email confirmation message");
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            var request = _httpContextAccessor.HttpContext.Request;
            var confirmationLink = $"{request.Scheme}://{request.Host}/Account/ConfirmEmail?userId={user.Id}&token={HttpUtility.UrlEncode(token)}";

            var body = $"<h2>Hello {user.UserName}!</h2>" +
                       $"<p>Please confirm your email by clicking <a href='{confirmationLink}'>here</a></p>";

            await _emailService.SendEmailAsync(user.Email, "Confirm your email", body);
            _logger.LogInformation("Email confirmation message sent");
        }

        public async Task SendEmailResetPasswordAsync(User user)
        {
            _logger.LogInformation("Sending password reset message");
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var request = _httpContextAccessor.HttpContext.Request;
            var callbackUrl = $"{request.Scheme}://{request.Host}/Account/ResetPassword?email={user.Email}&token={HttpUtility.UrlEncode(token)}";

            var body = $"<h2>Hello {user.UserName}!</h2>" +
                     $"<p>Please reset your password by clicking <a href='{callbackUrl}'>here</a>.</p>";

            await _emailService.SendEmailAsync(user.Email, "Reset Password", body);
            _logger.LogInformation("Password reset message sent");
        }
    }
}
