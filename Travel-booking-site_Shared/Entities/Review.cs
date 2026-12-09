


namespace Travel_booking_site_Shared.Entities
{
    public class Review : BaseEntity
    {
        [Range(1, 5)]
        public Byte Rating { get; set; }
        public bool IsApproved { get; set; } = true;
        [MaxLength(2000)]
        public string Comment { get; set; }

        // Relation 
        [ForeignKey(nameof(User))]
        public string UserId { get; set; }
        public User User { get; set; }

        [ForeignKey(nameof(Hotel))]
        public int HotelId { get; set; }
        public Hotel Hotel { get; set; }
    }
}
