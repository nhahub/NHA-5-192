
namespace Travel_booking_site.BLL.ModelVM.Hotel
{
    public class GetHotelVM
    {
        public int? Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(100)]
        public string City { get; set; }
        [MaxLength(300)]
        public string Address { get; set; }
        public string Description { get; set; }
        [Range(1, 5)]
        public Byte StarRating { get; set; }
        public string? Image { get; set; }

        public ICollection<GetReviewVM>? Reviews { get; set; }
    }
}
