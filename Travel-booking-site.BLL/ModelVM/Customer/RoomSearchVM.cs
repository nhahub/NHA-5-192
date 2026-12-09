
namespace Travel_booking_site.BLL.ModelVM.Customer
{
    public class RoomSearchVM
    {
        public string? Location { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? CheckInDate { get; set; } = DateTime.Today;

        [Required]
        [DataType(DataType.Date)]
        public DateTime? CheckOutDate { get; set; } = DateTime.Today.AddDays(1);

        [Range(1, 20)]
        public byte NumberOfOccupants { get; set; }
    }
}