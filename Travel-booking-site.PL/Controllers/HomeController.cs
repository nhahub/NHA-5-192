

using System.Threading.Tasks;

namespace Travel_booking_site.PL.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ICurrentUserService _currentUserService;
        public HomeController(ILogger<HomeController> logger, ICurrentUserService currentUserService)
        {
            _logger = logger;
            _currentUserService = currentUserService;
        }

        public IActionResult Index()
        {
            if (User.IsInRole("Owner"))
            {
                return RedirectToAction("GetHotelsById", "Hotel");
            }
            return RedirectToAction("GetAllRooms", "Customer");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult About()
        {
            return View();
        }
        [Authorize]
        public async Task<IActionResult> Contact()
        {
            var username = _currentUserService.UserName;
            var email = _currentUserService.UserEmail;
            return View(new Tuple<string, string>(username, email));
        }
    }
}
