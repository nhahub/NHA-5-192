
namespace Travel_booking_site.BLL.ModelVM.Booking
{
    public class CreateBookingVM
    {
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }
        public int RoomId { get; set; }
        public int? HotelId { get; set; }
    }
}
