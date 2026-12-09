
namespace Travel_booking_site.BLL.ModelVM.Room
{
    public class EditRoomVM
    {
        [MaxLength(200)]
        public string? Name { get; set; }
        public Byte? Capacity { get; set; }
        public RoomType? RoomType { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal? PricePerNight { get; set; }
        public AvailabilityStatus? AvailabilityStatus { get; set; } 
        public IFormFile? Image { get; set; }
    }
}
