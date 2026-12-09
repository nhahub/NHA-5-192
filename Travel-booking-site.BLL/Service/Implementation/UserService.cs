namespace Travel_booking_site.BLL.Service.Implementation
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IEmailVerificationService _emailVerificationService;
        private readonly ICurrentUserService _currentUserService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<UserService> _logger;

        public UserService(UserManager<User> userManager, SignInManager<User> signInManager,
            IEmailVerificationService emailVerificationService, ICurrentUserService currentUserService,
            IHttpContextAccessor httpContextAccessor, ILogger<UserService> logger)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _emailVerificationService = emailVerificationService;
            _currentUserService = currentUserService;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public async Task<SignInResult> LoginAsync(string email, string password)
        {
            var user = await _userManager.FindByEmailAsync(email);

            if (user == null)
            {
                _logger.LogWarning("Sign-in attempt failed");
                return SignInResult.Failed;
            }

            var result = await _signInManager.PasswordSignInAsync(user, password, isPersistent: true,
                lockoutOnFailure: false);
            if (result.Succeeded)
                _logger.LogInformation("User signed in");
            else
                _logger.LogWarning("Sign-in attempt failed");

            return result;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User signed out");
        }

        public async Task<IdentityResult> RegisterEmployeeAsync(RegisterUserVM model, string createdBy)
        {
            var exists = await _userManager.FindByEmailAsync(model.Email);
            if (exists != null)
                return IdentityResult.Failed();

            var user = new User
            {
                Name = model.Name,
                UserName = model.UserName,
                Email = model.Email,
                CreatedBy = createdBy,
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                // for debugging
                await _emailVerificationService.SendEmailConfirmationAsync(user);

                //var userEmail = _currentUserService.UserEmail;
                //if (userEmail is null)
                //{
                //    return IdentityResult.Failed();
                //}
                var createdUser = await _userManager.FindByEmailAsync(user.Email);
                var UserId = createdUser.Id;
                await AssignRoleAsync(UserId, model.Role ?? "Customer");
                _logger.LogInformation("User registration completed");
                //if (model.Role == null)
                //{
                //    await _userManager.AddToRoleAsync(user, "Customer");
                //}
                //else
                //{
                //    await _userManager.AddToRoleAsync(user, model.Role);
                //}
            }
            else
            {
                _logger.LogWarning("User registration failed");
            }

            return result;
        }


        public async Task<IdentityResult> ConfirmEmailAsync(string userId, string token)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(token))
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "UserId or token is invalid."
                });

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "User not found."
                });

            // Decode token if it came from URL
            //token = System.Net.WebUtility.UrlDecode(token);

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (result.Succeeded)
                _logger.LogInformation("Email confirmation completed");
            else
                _logger.LogWarning("Email confirmation failed");
            return result;
        }


        public async Task<AuthenticationProperties> GetGoogleLoginPropertiesAsync(string redirectUrl)
        {
            return new AuthenticationProperties
            {
                RedirectUri = redirectUrl
            };
        }

        public async Task<User> HandleGoogleLoginCallbackAsync(string? id)
        {
            // This gets the data returned from Google AFTER login
            var result = await _httpContextAccessor.HttpContext
                .AuthenticateAsync(IdentityConstants.ExternalScheme);

            if (!result.Succeeded)
            {
                _logger.LogWarning("External sign-in authentication failed");
                return null;
            }

            var externalUser = result.Principal;

            var email = externalUser.FindFirst(ClaimTypes.Email)?.Value;
            var name = externalUser.FindFirst(ClaimTypes.Name)?.Value;
            var googleId = externalUser.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (email == null)
                return null;

            // Check existing user
            // var user = await _userManager.FindByEmailAsync(email);
            var user = await _userManager.FindByLoginAsync("Google", googleId!);
            if (user == null)
            {
                User currentUser = await _userManager.FindByIdAsync(id);

                user = new User
                {
                    UserName = email,
                    Email = email,
                    Name = name,
                    EmailConfirmed = true,
                    CreatedBy = currentUser?.UserName ?? "System"
                };
                var createResult = await _userManager.CreateAsync(user);
                if (createResult.Succeeded)
                {
                    await _userManager.AddToRoleAsync(user, "Customer");

                    await _userManager.AddLoginAsync(
                        user,
                        new UserLoginInfo("Google", googleId, "Google")
                    );
                }
            }

            // Sign user into your app
            await _signInManager.SignInAsync(user, isPersistent: false);
            _logger.LogInformation("External sign-in completed");

            // Clean up the external cookie
            await _httpContextAccessor.HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            return user;
        }

        public async Task<bool> SetPasswordAsync(User user, string newPassword)
        {
            var result = await _userManager.AddPasswordAsync(user, newPassword);
            if (result.Succeeded)
                _logger.LogInformation("Password was set for account");
            else
                _logger.LogWarning("Setting account password failed");
            return result.Succeeded;
        }

        public async Task<IdentityResult> ForgotPassword(ForgotPasswordVM model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
            {
                _logger.LogInformation("Password reset request processed");
                return IdentityResult.Failed(new IdentityError());
            }

            await _emailVerificationService.SendEmailResetPasswordAsync(user);
            _logger.LogInformation("Password reset request processed");
            return IdentityResult.Success;
        }

        public async Task<IdentityResult> ResetPassword(ResetPasswordVM model)
        {
            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null)
                return IdentityResult.Failed(new IdentityError());

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.Password);

            if (result.Succeeded)
                _logger.LogInformation("Password reset completed");
            else
                _logger.LogWarning("Password reset failed");
            return result;
        }

        public async Task<bool> UpdateProfileAsync(EditProfileVM model)
        {
            if (string.IsNullOrEmpty(_currentUserService.UserEmail))
            {
                return false;
            }

            User? user = await _currentUserService.GetUser();
            if (user == null)
            {
                return false;
            }

            if (model.Email != user.Email)
            {
                var token = await _userManager.GenerateChangeEmailTokenAsync(user, model.Email);
                await _userManager.ChangeEmailAsync(user, model.Email, token);

                user.EmailConfirmed = false;
                await _emailVerificationService.SendEmailConfirmationAsync(user);
            }


            user.Name = model.Name ?? user.Name;
            user.Email = model.Email ?? user.Email;
            user.PhoneNumber = model.PhoneNumber ?? user.PhoneNumber;
            user.Country = model.Country ?? user.Country;
            if (model.ProfileImage != null)
            {
                string? image = Upload.UploadFile("Files/Users", model.ProfileImage);
                user.ProfileImage = image ?? model.CurrentProfileImage;
            }

            await _userManager.UpdateAsync(user);

            _logger.LogInformation("Account profile updated");
            return true;
        }

        public async Task<ProfileVM> Profile()
        {
            User? user = await _currentUserService.GetUser();
            if (user == null)
            {
                return null;
            }

            var profile = new ProfileVM
            {
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                ProfileImage = user.ProfileImage,
                Country = user.Country,
            };
            return profile;
        }

        public async Task<bool> AssignRoleAsync(string userId, string role)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;
            var existing = await _userManager.GetRolesAsync(user);
            if (existing == null)
            {
                return true;
            }

            var result = await _userManager.AddToRoleAsync(user, role);
            return result.Succeeded;
        }

        public async Task<bool> AssignClaimAsync(string userId, string type, string value)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return false;

            var existing = await _userManager.GetClaimsAsync(user);
            if (existing.Any(c => c.Type == type && c.Value == value))
                return true;

            var result = await _userManager.AddClaimAsync(user, new Claim(type, value));
            return result.Succeeded;
        }
    }
}