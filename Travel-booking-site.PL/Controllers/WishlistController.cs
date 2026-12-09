namespace Travel_booking_site.PL.Controllers
{
    [Authorize]
    public class WishlistController : Controller
    {
        private readonly IWishlistService _wishlistService;

        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        public async Task<IActionResult> Wishlist()
        {
            var result = await _wishlistService.GetMyWishlistAsync();
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Toggle(int roomId)
        {
            var result = await _wishlistService.ToggleWishlistAsync(roomId);
            return Json(new { success = !result.IsHaveErrorOrNo, status = result.result });
        }
    }
}