

namespace Travel_booking_site_Shared.Entities
{
    public class Room : BaseEntity
    {

        [Required, MaxLength(200)]
        //public string? Name { get; set; }

        public Byte Capacity { get; set; }
        public RoomType RoomType { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PricePerNight { get; set; }
        public AvailabilityStatus AvailabilityStatus { get; set; } = AvailabilityStatus.Available;
        public string ImageURL { get; set; }

        // Relation 
        [ForeignKey(nameof(Hotel))]
        public int HotelId { get; set; }
        public Hotel Hotel { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
