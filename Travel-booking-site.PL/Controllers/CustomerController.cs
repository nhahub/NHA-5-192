using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Travel_booking_site.BLL.ModelVM.Customer;
using Travel_booking_site.BLL.Service.Interface;

namespace Travel_booking_site.PL.Controllers
{
    [Authorize(Roles ="Customer")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;

        public CustomerController(ICustomerService customerService, IRoomService roomService)
        {
            _customerService = customerService;
            _roomService = roomService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRooms()
        {
            Response<List<GetRoomVM>>? rooms = await _roomService.GetAllRooms();
            return View(rooms);
        }

        [HttpPost]
        public async Task<IActionResult> Search(RoomSearchVM searchModel)
        {
            if (!ModelState.IsValid) return View("GetAllRooms", searchModel);

            var response = await _customerService.SearchRoomsAsync(searchModel);

            if (response.IsHaveErrorOrNo)
            {
                ModelState.AddModelError("", response.ErrorMessage);
                TempData["AlertMessage"] = response.ErrorMessage;
                TempData["AlertType"] = "danger";

                return View("GetAllRooms");
            }

            TempData["AlertMessage"] = "Data Filtered successfully";
            TempData["AlertType"] = "success"; 
            return View("GetAllRooms", response);
        }
    }
}