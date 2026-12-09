
namespace Travel_booking_site.BLL.ModelVM.Room
{
    public class GetRoomVM
    {
        public int? ID { get; set; }

        public int? HotelId { get; set; }
        [Required, MaxLength(200)]
        public string? Name { get; set; }
        public Byte Capacity { get; set; }
        public RoomType RoomType { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal PricePerNight { get; set; }
        public AvailabilityStatus AvailabilityStatus { get; set; }
        public string ImageURL { get; set; }
        public bool IsBooked { get; set; } = false;
        public string? BookedById { get; set; }
        public bool? IsYourBooked { get; set; } = false;
        public string? BookedByName { get; set; }
        public string? BookedByEmail { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public bool IsWishlisted { get; set; } = false;
    }
}
