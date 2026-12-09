using Travel_booking_site.BLL.ModelVM.Review;

namespace Travel_booking_site.PL.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(CreateReviewVM model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid review data.";
                return RedirectToAction("MyBookings", "Booking");
            }

            var result = await _reviewService.AddReviewAsync(model);

            if (result.IsHaveErrorOrNo)
            {
                TempData["Error"] = result.ErrorMessage;
            }
            else
            {
                TempData["Success"] = "Thank you! Your review has been posted.";
            }

            return RedirectToAction("MyBookings", "Booking");
        }
    }
}