
namespace Travel_booking_site.BLL.Service.Implementation
{
    public class RoomBookingService : IRoomBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<RoomBookingService> _logger;
        public RoomBookingService(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, ILogger<RoomBookingService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task<Response<bool>?> ChangeRoomStatusAsync(int roomId)
        {
            var room = _unitOfWork.Rooms.Query(r => r.Id == roomId).FirstOrDefault();
            if (room == null)
            {
                _logger.LogWarning("Cannot change status for room {RoomId}: room was not found", roomId);
                return new Response<bool>(false, "Room is null", true);
            }

            room.AvailabilityStatus = room.AvailabilityStatus switch
            {
                AvailabilityStatus.Available => AvailabilityStatus.Booked,
                AvailabilityStatus.Booked => AvailabilityStatus.Available,
                _ => room.AvailabilityStatus
            };

            room.UpdatedBy = _currentUserService.UserName;
            room.UpdatedOn = DateTime.UtcNow;

            await _unitOfWork.SaveAsync();
            _logger.LogInformation("Room {RoomId} status changed to {AvailabilityStatus}", roomId, room.AvailabilityStatus);
            return new Response<bool>(true, "change Status Successfully", false);

        }

       
        public async Task<Response<GetBookingVM>> GetBookingsByRoomId(int id)
        {
            if (id < 1)
                throw new ArgumentOutOfRangeException(nameof(id));

            var booking = await _unitOfWork.Bookings
                                .Query(b => b.RoomId == id && b.CheckOut > DateTime.Now, q => q.Include(r => r.Room))
                                .FirstOrDefaultAsync();

            if (booking is null)
                return new Response<GetBookingVM>(null, "No Data Exists", true);

            var mapp = _mapper.Map<GetBookingVM>(booking);
            return new Response<GetBookingVM>(mapp, "Data Retrieved Successfully", false);

        }

        public async Task<Room> UpdateRoomStatusAsync(int roomId)
        {
            var room = _unitOfWork.Rooms.Query(r => r.Id == roomId).FirstOrDefault();
            var booking = _unitOfWork.Bookings.Query(b => b.RoomId == roomId, e => e.OrderByDescending(e => e.CheckOut)).FirstOrDefault();
            if (room is null)
            {
                throw new InvalidOperationException();
            }
            if (booking is not null)
            {
                if (booking.CheckOut <= DateTime.UtcNow &&
                    room.AvailabilityStatus != AvailabilityStatus.Available)
                {
                    room.AvailabilityStatus = AvailabilityStatus.Available;
                    _logger.LogInformation("Room {RoomId} marked available after checkout", roomId);
                }
            }

            await _unitOfWork.SaveAsync();
            return room;
        }
    }

}
