
namespace Travel_booking_site.BLL.ModelVM.Account
{
    public class RegisterUserVM
    {
        public string Name { get; set; }
        public string UserName { get; set; }
        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Compare("Password")]
        public string ConfirmPassword { get; set; }
        public string Email { get; set; }
        public string? Role { get; set; }
    }
}
