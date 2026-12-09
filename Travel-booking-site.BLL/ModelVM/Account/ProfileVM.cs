namespace Travel_booking_site.BLL.ModelVM.Account
{
    public class ProfileVM
    {
        [Required]
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        public string? Country { get; set; }

        // Optional profile image
        public string? ProfileImage { get; set; }
    }
}
