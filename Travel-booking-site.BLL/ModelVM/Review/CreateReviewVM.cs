
namespace Travel_booking_site.BLL.ModelVM.Review
{
    public class CreateReviewVM
    {
        [Required]
        public int HotelId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Please select a rating between 1 and 5")]
        public byte Rating { get; set; }

        [Required(ErrorMessage = "Please write a comment")]
        [MaxLength(2000)]
        public string Comment { get; set; }
    }
}