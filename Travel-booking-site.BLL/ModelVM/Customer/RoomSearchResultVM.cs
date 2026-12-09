namespace Travel_booking_site.BLL.ModelVM.Customer
{
    public class RoomSearchResultVM
    {
        public int? RoomId { get; set; }
        public string? HotelName { get; set; } 
        public string? City { get; set; }
        public string? RoomName { get; set; }
        public decimal? PricePerNight { get; set; }
        public string? ImageURL { get; set; }
        public byte? Capacity { get; set; }
        public double? HotelRating { get; set; }
    }
}