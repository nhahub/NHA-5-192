
namespace Travel_booking_site.BLL.ModelVM.Room
{
    public class RoomsPageVM
    {
        public Response<List<GetRoomVM>>? Rooms { get; set; }
        public CreateRoomVM? CreateRoom { get; set; }
        public int? HotelId { get; set; }
    }

}
