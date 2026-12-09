
namespace Travel_booking_site.BLL.Service.Interface
{
    public interface ICustomerService
    {
        Task<Response<List<GetRoomVM>>> SearchRoomsAsync(RoomSearchVM search);
    }
}