
namespace Travel_booking_site.BLL.Service.Interface
{
    public interface IBookingSerivce
    {
        Task<Response<GetBookingVM>> GetBookingsByRoomId(int id);
        Task<Response<GetBookingVM>> CreateBooking(CreateBookingVM model);
        Task<Response<List<GetBookingVM>>> MyBooking();

        Task<Response<GetBookingVM>> GetBookingInfo(int id);
        Task<Response<bool>> CancelBooking(int bookingId);
        Task<Response<List<GetBookingVM>>> GetBookingsByHotel(int hotelId);

    }
}
