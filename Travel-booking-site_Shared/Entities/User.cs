

namespace Travel_booking_site_Shared.Entities
{
    public class User : IdentityUser
    {
        [Required, MaxLength(200)]
        public string Name { get; set; }
        public string? ProfileImage { get; set; }
        public string? Country { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public DateTime? UpdatedOn { get; set; }
        public DateTime? DeletedOn { get; set; }

        public string CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public string? DeletedBy { get; set; }

        // Relation 
        public ICollection<Booking> Bookings { get; set; }
        public ICollection<Review> Reviews { get; set; }
        public ICollection<Hotel> Hotels { get; set; } // if Owner
    }
}
