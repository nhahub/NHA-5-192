

namespace Travel_booking_site.PL.Controllers
{

    public class RoomController : Controller
    {
        private readonly IRoomService _roomService;
        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> GetRoomsByOwnerId(int hotelId)

        {
            Response<List<GetRoomVM>>? result = await _roomService.GetRoomsByHotel(hotelId);

            var vm = new RoomsPageVM
            {
                Rooms = result,
                HotelId = hotelId,
                CreateRoom = new CreateRoomVM
                {
                    HotelId = hotelId
                }
            };
            return View(vm);
        }

        [Authorize(Roles = "Customer, Owner")]
        public async Task<IActionResult> Details(int id, int idHotel)
        {
            Response<GetRoomVM>? result = await _roomService.GetRoomById(id);
            result.result.HotelId = idHotel;
            return View(result);
        }


        [Authorize(Roles = "Owner")]
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _roomService.DeleteRoom(id);

            return Json(new
            {
                success = !result.IsHaveErrorOrNo,
                message = result.ErrorMessage,
                redirectUrl = Url.Action("GetRoomsByOwnerId", "Room")
            });
        }

        [Authorize(Roles = "Owner")]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditRoomVM model)
        {
            if (!ModelState.IsValid)
                return Json(new { success = false, message = "Invalid input" });
            var result = await _roomService.EditRoom(id, model);

            return Json(new { success = result.result, message = result.ErrorMessage });
        }

        [Authorize(Roles = "Owner")]
        [HttpPost]
        public async Task<IActionResult> ChangeStatus(int id)
        {
            var result = await _roomService.ChangeRoomStatusAsync(id);
            return Json(new
            {
                success = !result.IsHaveErrorOrNo,
                message = result.ErrorMessage,
                redirectUrl = Url.Action("Details", "Room")
            });
        }


        [Authorize(Roles = "Owner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add([FromForm] RoomsPageVM model)
        {
            // Validate only CreateRoom
            if (!TryValidateModel(model.CreateRoom))
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                return Json(new
                {
                    success = false,
                    message = string.Join(" | ", errors)
                });
            }

            // Add room
            var room = await _roomService.AddRoom(model.CreateRoom);

            if (room == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Failed to add room."
                });
            }

            // Render partial view to string
            var html = await this.RenderViewAsync("_RoomCard", room, true);

            return Json(new
            {
                success = true,
                message = "Room added successfully",
                html
            });
        }




    }
}
