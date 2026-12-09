
namespace Travel_booking_site.BLL.Service.Interface
{
    public interface IReviewService
    {
        Task<Response<bool>> AddReviewAsync(CreateReviewVM model);
    }
}