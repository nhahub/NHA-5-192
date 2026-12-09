namespace Travel_booking_site.BLL.ModelVM.Hotel
{
    public class OwnerDashboardVM
    {
        public int HotelId { get; set; }
        public string HotelName { get; set; }
        public int TotalRooms { get; set; }
        public int BookedRooms { get; set; }
        public int AvailableRooms { get; set; }

        public int OccupancyRate => TotalRooms == 0 ? 0 : (int)((double)BookedRooms / TotalRooms * 100);
    }
}