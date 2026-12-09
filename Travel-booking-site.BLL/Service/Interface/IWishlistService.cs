
namespace Travel_booking_site.BLL.Service.Interface
{
    public interface IWishlistService
    {
        Task<Response<string>> ToggleWishlistAsync(int roomId);
        Task<Response<List<GetRoomVM>>> GetMyWishlistAsync();
    }
}