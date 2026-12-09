
namespace Travel_booking_site.BLL.Service.Implementation
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;
        private readonly ILogger<WishlistService> _logger;

        public WishlistService(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IMapper mapper, ILogger<WishlistService> logger)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<Response<string>> ToggleWishlistAsync(int roomId)
        {
            var userId = _currentUserService.UserId;
            if (userId == null)
            {
                _logger.LogWarning("Wishlist update rejected because there is no authenticated user");
                return new Response<string>(null, "User not logged in", true);
            }

            var existing = await _unitOfWork.Wishlists
                .Query(w => w.UserId == userId && w.RoomId == roomId)
                .FirstOrDefaultAsync();

            if (existing != null)
            {
                _unitOfWork.Wishlists.Remove(existing);
                await _unitOfWork.SaveAsync();
                _logger.LogInformation("Room {RoomId} removed from wishlist", roomId);
                return new Response<string>("Removed", "Removed from wishlist", false);
            }
            else
            {
                var wishlist = new Wishlist
                {
                    UserId = userId,
                    RoomId = roomId,
                    CreatedOn = DateTime.UtcNow // Explicitly set date
                };

                await _unitOfWork.Wishlists.AddAsync(wishlist);
                await _unitOfWork.SaveAsync();
                _logger.LogInformation("Room {RoomId} added to wishlist", roomId);
                return new Response<string>("Added", "Added to wishlist", false);
            }
        }

        public async Task<Response<List<GetRoomVM>>> GetMyWishlistAsync()
        {
            var userId = _currentUserService.UserId;
            if (userId == null) return new Response<List<GetRoomVM>>(new List<GetRoomVM>(), "User not logged in", true);

            var wishlists = await _unitOfWork.Wishlists
                .GetQueryable() 
                .Where(w => w.UserId == userId)
                .Include(w => w.Room)
                .ThenInclude(r => r.Hotel)
                .Select(w => w.Room)
                .ToListAsync();

            var map = _mapper.Map<List<GetRoomVM>>(wishlists);

            map.ForEach(r => r.IsWishlisted = true);

            return new Response<List<GetRoomVM>>(map, "Success", false);
        }
    }
}