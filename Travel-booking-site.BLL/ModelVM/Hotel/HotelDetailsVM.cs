

namespace Travel_booking_site.BLL.ModelVM.Hotel
{
    public class HotelDetailsVM
    {
        public int HotelId { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Description { get; set; }
        public double Rating { get; set; }

        public string MainImageUrl { get; set; }


        public List<GetReviewVM> Reviews { get; set; }
    }

}
