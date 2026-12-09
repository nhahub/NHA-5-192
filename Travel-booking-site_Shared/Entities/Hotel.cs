 

namespace Travel_booking_site_Shared.Entities
{
    public class Hotel : BaseEntity
    {
        [Required, MaxLength(100)]
        public string City { get; set; }
        [MaxLength(300)]
        public string Address { get; set; }
        public string Description { get; set; }
        [Range(1, 5)]
        public Byte StarRating { get; set; }
        public string ImageURL { get; set; }
        public bool IsActive { get; set; } = false;

        // Relation 
        [Required]
        [ForeignKey(nameof(Owner))]
        public string OwnerId { get; set; }
        public User Owner { get; set; }
        public ICollection<Room> Rooms { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
