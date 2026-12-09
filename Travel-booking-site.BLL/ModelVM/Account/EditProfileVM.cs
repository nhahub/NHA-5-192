
namespace Travel_booking_site.BLL.ModelVM.Account
{
    public class EditProfileVM
    {
        [Display(Name = "Full Name")]
        public string? Name { get; set; }

        [EmailAddress]
        public string? Email { get; set; }   // Read-only in most cases

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }
        public string? Country { get; set; }


        // OPTIONAL — If you allow uploading a new profile picture
        public IFormFile? ProfileImage { get; set; }

        // If you store an existing profile picture path
        public string? CurrentProfileImage { get; set; }
    }

}

