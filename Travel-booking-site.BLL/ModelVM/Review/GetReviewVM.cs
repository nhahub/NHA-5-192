

namespace Travel_booking_site.BLL.ModelVM.Review
{
    public class GetReviewVM
    {
        public string? UserName { get; set; }
        public string? Comment { get; set; }
        //public int? Stars { get; set; }
        public DateTime CreatedOn { get; set; }
        [Range(1, 5)]
        public Byte? Rating { get; set; }
        public bool? IsApproved { get; set; }

        public string? UserId { get; set; }
        public int? HotelId { get; set; }

    }
}
