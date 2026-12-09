
namespace Travel_booking_site.BLL.ModelVM.Booking
{
    public class GetBookingVM
    {
        public int? Id { get; set; }
        public DateTime? CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }
        public DateTime? CreatedOn{ get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? TotalPrice { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public BookingStatus? BookingStatus { get; set; }
      
        public string ImageURL { get; set; }
        public string? HotelName { get; set; }
        public string? RoomName { get; set; }
        public string? UserId { get; set; }
        public string? UserName { get; set; }
        public int? HotelId { get; set; }
        public int? RoomId { get; set; }

    }
}
