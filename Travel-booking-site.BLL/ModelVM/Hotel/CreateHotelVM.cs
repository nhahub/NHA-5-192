

namespace Travel_booking_site.BLL.ModelVM.Hotel
{
    public class CreateHotelVM
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(100)]
        public string City { get; set; }
        [MaxLength(300)]
        public string Address { get; set; }
        public string Description { get; set; }
        [Range(1, 5)]
        public Byte StarRating { get; set; }
        public IFormFile? Image { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
