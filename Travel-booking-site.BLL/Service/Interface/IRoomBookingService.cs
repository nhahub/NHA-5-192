
namespace Travel_booking_site.BLL.Service.Interface
{
    public interface IRoomBookingService
    {
        Task<Response<bool>?> ChangeRoomStatusAsync(int roomId);
        Task<Response<GetBookingVM>> GetBookingsByRoomId(int id);
        Task<Room> UpdateRoomStatusAsync(int roomId);

    }

}
