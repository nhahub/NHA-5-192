

namespace Travel_booking_site.BLL.Service.Interface
{
    public interface IRoomService
    {
        Task<GetRoomVM>? AddRoom(CreateRoomVM room);
        Task<Response<bool>> DeleteRoom(int id);
        Task<Response<bool>> EditRoom(int id,EditRoomVM room);
        Task<Response<List<GetRoomVM>>> GetRoomsByHotel(int HotelId);
        Task<Response<GetRoomVM>> GetRoomById(int id);
        Task<Response<List<GetRoomVM>>> GetAllRooms();
        Task<Response<bool>> ChangeRoomStatusAsync(int roomId);

    }
}
