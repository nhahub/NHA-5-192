using Microsoft.AspNetCore.Mvc;
using Travel_booking_site.BLL.ModelVM.Booking;

namespace Travel_booking_site.PL.Controllers
{
    public class BookingController : Controller
    {
        private readonly IBookingSerivce _bookingSerivce;
        private readonly IHotelService _hotelService;

        public BookingController(IBookingSerivce bookingSerivce, IHotelService hotelService)
        {
            _bookingSerivce = bookingSerivce;
            _hotelService = hotelService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> BookRoom(CreateBookingVM model)

        {
            var result = await _bookingSerivce.CreateBooking(model);
            return RedirectToAction("MyBookings");
        }
        [Authorize(Roles ="Customer")]
        public async Task<IActionResult> MyBookings()
        {
            Response<List<GetBookingVM>>? result = await _bookingSerivce.MyBooking();
            return View(result);
        }


        public async Task<IActionResult> Details(int id)
        {
            var result = await _bookingSerivce.GetBookingInfo(id);
            return View(result.result);
        }


        [HttpPost]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CancelBooking(int bookingId)
        {
            var result = await _bookingSerivce.CancelBooking(bookingId);
            if (!result.result)
            {
                TempData["AlertMessage"] = result.ErrorMessage;
                TempData["AlertType"] = "danger";
            }
           else
            {
                TempData["AlertMessage"] = "Booking cancelled successfully";
                TempData["AlertType"] = "success";
            }

                return RedirectToAction("MyBookings");

        }
        public async Task<IActionResult> GetBookingsByHotel(int hotelId)
        {
            var result =await _bookingSerivce.GetBookingsByHotel(hotelId);
            return View(result.result);
        }

        public async Task<IActionResult> GetHotelsById()
        {
            Response<List<GetHotelVM>>? result = await _hotelService.GetHotelAboutUserAsync();

            return View(result);
        }
    }
}
