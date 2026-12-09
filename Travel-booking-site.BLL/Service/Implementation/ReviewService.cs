

namespace Travel_booking_site.BLL.Service.Implementation
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<ReviewService> _logger;

        public ReviewService(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, ILogger<ReviewService> logger)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task<Response<bool>> AddReviewAsync(CreateReviewVM model)
        {
            try
            {
                var userId = _currentUserService.UserId;
                if (userId == null)
                {
                    _logger.LogWarning("Review submission rejected because there is no authenticated user");
                    return new Response<bool>(false, "User not found", true);
                }

                // Optional: Check if user has actually stayed at this hotel before allowing review
                // boolean hasStayed = _unitOfWork.Bookings.Query(b => b.UserId == userId && b.Room.HotelId == model.HotelId && b.BookingStatus == BookingStatus.Completed).Any();

                var review = new Review
                {
                    HotelId = model.HotelId,
                    UserId = userId,
                    Rating = model.Rating,
                    Comment = model.Comment,
                    CreatedOn = DateTime.Now,
                    CreatedBy = _currentUserService.UserName ?? "User",
                    IsApproved = true // Auto-approve or set to false for moderation
                };

                await _unitOfWork.Reviews.AddAsync(review);
                await _unitOfWork.SaveAsync();

                _logger.LogInformation("Review {ReviewId} submitted for hotel {HotelId}", review.Id, review.HotelId);
                return new Response<bool>(true, "Review added successfully", false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Review submission failed for hotel {HotelId}", model.HotelId);
                return new Response<bool>(false, ex.Message, true);
            }
        }
    }
}