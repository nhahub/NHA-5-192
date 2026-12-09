namespace Travel_booking_site.PL.Controllers
{
    [Authorize(Roles = "Owner")]
    public class HotelController : Controller
    {

        private readonly IHotelService _hotelService;
        public HotelController(IHotelService hotelService)
        {
            _hotelService = hotelService;
        }
        public async Task<IActionResult> Index()
        {
            Response<List<GetHotelVM>>? hotels = await _hotelService.GetHotels();
            return View(hotels);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateHotelVM model)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Create");
            }
            var result = await _hotelService.CreateHotelAsync(model);
            return View("MyHotels");
        }

        public async Task<IActionResult> Details(int id)
        {
            Response<GetHotelVM>? result = await _hotelService.GetHotelById(id);

            return View(result);
        }



        public async Task<IActionResult> GetHotelsById()
        {
            Response<List<GetHotelVM>>? result = await _hotelService.GetHotelAboutUserAsync();

            return View(result);
        }
        [Authorize(Roles = "Owner")]
        public async Task<IActionResult> Dashboard()
        {
            var result = await _hotelService.GetOwnerDashboardStats();
            return View(result);
        }
    }
}
