
namespace Travel_booking_site.BLL.ModelVM.Room
{
    public class CreateRoomVM
    {
        public int HotelId { get; set; }
        [Required, MaxLength(200)]
        public string? Name { get; set; }
        public Byte Capacity { get; set; }
        public RoomType RoomType { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal PricePerNight { get; set; }
        public AvailabilityStatus AvailabilityStatus { get; set; } = AvailabilityStatus.Available;
        public IFormFile? Image { get; set; }

    }
}
