
namespace Travel_booking_site.BLL.Service.Implementation
{
    public class HotelService : IHotelService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<HotelService> _logger;

        public HotelService(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, ILogger<HotelService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task<bool> CreateHotelAsync(CreateHotelVM model)
        {
            if (model.Image is null)
            {
                _logger.LogWarning("Hotel creation rejected because no image was supplied");
                return false;
            }
            string image = null;
            if (model.Image != null)
            {
                image = Upload.UploadFile("Files/Hotels", model.Image);
            }
            var ownerId = _currentUserService.UserId;
            var ownerName = _currentUserService.UserName;
            if (ownerId == null)
            {
                _logger.LogWarning("Hotel creation rejected because no authenticated owner was available");
                return false;
            }
            var hotel = new Hotel()
            {
                Address = model.Address,
                City = model.City,
                ImageURL = image,
                Name = model.Name,
                Description = model.Description,
                StarRating = model.StarRating,
                IsActive = true,
                OwnerId = ownerId,
                CreatedBy = ownerName
            };
            await _unitOfWork.Hotels.AddAsync(hotel);
            await _unitOfWork.SaveAsync();
            _logger.LogInformation("Hotel {HotelId} created", hotel.Id);
            return true;
        }

        public Task<Response<bool>> DeleteHotelAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Response<List<GetHotelVM>>> GetHotelAboutUserAsync()
        {
            var userId = _currentUserService.UserId;
            List<Hotel>? result = _unitOfWork.Hotels.Query(h => h.OwnerId == userId).ToList();
            if (result == null)
            {
                return new Response<List<GetHotelVM>>(null, "An Error Is Occured", true);
            }
            var mapp = _mapper.Map<List<GetHotelVM>>(result);
            return new Response<List<GetHotelVM>>(mapp, null, false);

        }

      
        public async Task<Response<GetHotelVM>> GetHotelById(int id)
        {
            if (id == 0) return new Response<GetHotelVM>(null, "Id Isn't passed", true);

            var hotel1 = await _unitOfWork.Hotels.GetByIdAsync(id);
            if (hotel1 == null) return new Response<GetHotelVM>(null, "Hotel is null", true);

            var hotel = _unitOfWork.Hotels.Query(h => h.Id == id, q => q.Include(h=>h.Reviews).ThenInclude(r => r.User)).FirstOrDefault();
            if (hotel is null) return new Response<GetHotelVM>(null, "Data Is Not Exist", true);
            var mapp = _mapper.Map<GetHotelVM>(hotel);
            return new Response<GetHotelVM>(mapp, "Data Retrived Successfully", false);

        }

        public async Task<Response<List<GetHotelVM>>> GetHotels()
        {
            var hotels = _unitOfWork.Hotels.Query().ToList();
            var result = _mapper.Map<List<GetHotelVM>>(hotels);
            return new Response<List<GetHotelVM>>(result, null, false);
        }

        public Task<Response<GetHotelVM>> UpdateHotelAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Response<List<OwnerDashboardVM>>> GetOwnerDashboardStats()
        {
            var userId = _currentUserService.UserId;
            if (userId == null) return new Response<List<OwnerDashboardVM>>(null, "User not found", true);

            var hotels = await _unitOfWork.Hotels
                .Query(h => h.OwnerId == userId, q => q.Include(h => h.Rooms))
                .ToListAsync();

            if (hotels == null || !hotels.Any())
            {
                return new Response<List<OwnerDashboardVM>>(new List<OwnerDashboardVM>(), "No hotels found", false);
            }

            var stats = hotels.Select(h => new OwnerDashboardVM
            {
                HotelId = h.Id,
                HotelName = h.Name,
                TotalRooms = h.Rooms.Count,
                BookedRooms = h.Rooms.Count(r => r.AvailabilityStatus == AvailabilityStatus.Booked),
                AvailableRooms = h.Rooms.Count(r => r.AvailabilityStatus == AvailabilityStatus.Available)
            }).ToList();

            return new Response<List<OwnerDashboardVM>>(stats, "Stats retrieved", false);
        }
    }
}
