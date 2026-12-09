
namespace Travel_booking_site.BLL.ModelVM.Account
{

    public class ForgotPasswordVM
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }

}
