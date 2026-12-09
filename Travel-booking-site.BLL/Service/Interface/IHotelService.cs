
namespace Travel_booking_site.BLL.Service.Interface
{
    public interface IHotelService
    {
        Task<Response<List<GetHotelVM>>> GetHotelAboutUserAsync();
        Task<Response<List<GetHotelVM>>> GetHotels();
        Task<Response<bool>> DeleteHotelAsync(int id);
        Task<Response<GetHotelVM>> UpdateHotelAsync(int id);
        Task<bool> CreateHotelAsync(CreateHotelVM model);
        Task<Response<GetHotelVM>> GetHotelById(int id);
        Task<Response<List<OwnerDashboardVM>>> GetOwnerDashboardStats();
    }
}
