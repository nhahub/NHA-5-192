
namespace Travel_booking_site.BLL.Service.Implementation
{
    public class BookingSerivce : IBookingSerivce
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly IRoomBookingService _roomBookingService;
        private readonly ILogger<BookingSerivce> _logger;

        public BookingSerivce(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, IRoomBookingService roomBookingService, ILogger<BookingSerivce> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
            _roomBookingService = roomBookingService;
            _logger = logger;
        }
        public async Task<Response<GetBookingVM>> GetBookingsByRoomId(int id)
        {
            return await _roomBookingService.GetBookingsByRoomId(id);
        }
        public async Task<Response<GetBookingVM>> CreateBooking(CreateBookingVM model)
        {
            if (model == null) throw new ArgumentNullException(nameof(model));
            var booking = new Booking()
            {
                CheckIn = model.CheckInDate,
                CheckOut = model.CheckOutDate,
                CreatedOn = DateTime.Now,
                BookingStatus = BookingStatus.Confirmed,
                CreatedBy = "System",
                PaymentStatus = PaymentStatus.Pending,
                RoomId = model.RoomId,
                UserId = _currentUserService.UserId,
                TotalPrice = model.TotalPrice,
            };
            var result = await _unitOfWork.Bookings.AddAsync(booking);
            if (result == null)
            {
                _logger.LogError("Booking could not be created for room {RoomId}", model.RoomId);
                return new Response<GetBookingVM>(null, "An Error Occured", true);
            }
            var _ = await _roomBookingService.ChangeRoomStatusAsync(result.RoomId);
            var mapp = _mapper.Map<GetBookingVM>(result);
            _logger.LogInformation("Booking {BookingId} created for room {RoomId}", result.Id, result.RoomId);
            return new Response<GetBookingVM>(mapp, "Data Retrived Successfully", false);
        }

        public async Task<Response<List<GetBookingVM>>> MyBooking()
        {
            string userId = _currentUserService.UserId!;
            var bookings = _unitOfWork.Bookings.Query(b => b.CheckOut > DateTime.UtcNow && b.UserId == userId, b => b.Include(r => r.Room).ThenInclude(h => h.Hotel)).ToList();
            if (bookings is null) return new Response<List<GetBookingVM>>(null, "An Error Ocurred", true);
            //var map = _mapper.Map<List<GetBookingVM>>(bookings);
            var map = new List<GetBookingVM>();
            foreach (var booking in bookings)
            {
                map.Add(new GetBookingVM
                {
                    BookingStatus = booking.BookingStatus,
                    CheckIn = booking.CheckIn,
                    CheckOut = booking.CheckOut,
                    HotelId = booking.Room.HotelId,
                    HotelName = booking.Room.Hotel.Name,
                    Id = booking.Id,
                    ImageURL = booking.Room.ImageURL,
                    PaymentStatus = booking.PaymentStatus,
                    RoomId = booking.RoomId,
                    RoomName = booking.Room.Name,
                    TotalPrice = booking.TotalPrice,
                    UserId = userId
                });
            }
            return new Response<List<GetBookingVM>>(map, "Data Retrived Successfully", false);

        }

        public async Task<Response<GetBookingVM>> GetBookingInfo(int id)
        {
            if (id == 0) return new Response<GetBookingVM>(null, "Id isn't Assigned", true);
            var booking = await _unitOfWork.Bookings.Query(b => b.Id == id, b => b.Include(r => r.Room).ThenInclude(h => h.Hotel)).FirstOrDefaultAsync();

            //var booking = await _unitOfWork.Bookings.GetByIdAsync(id);
            if (booking == null) return new Response<GetBookingVM>(null, "An Error Occurred", true);

            string userId = _currentUserService.UserId!;
            var result = new GetBookingVM
            {
                BookingStatus = booking.BookingStatus,
                CheckIn = booking.CheckIn,
                CheckOut = booking.CheckOut,
                HotelId = booking.Room.HotelId,
                HotelName = booking.Room.Hotel.Name,
                Id = booking.Id,
                ImageURL = booking.Room.ImageURL,
                PaymentStatus = booking.PaymentStatus,
                RoomId = booking.RoomId,
                RoomName = booking.Room.Name,
                TotalPrice = booking.TotalPrice,
                UserId = userId,
                CreatedOn = booking.CreatedOn,
            };
            return new Response<GetBookingVM>(result, "Data Retrived Successfully", false);
        }

        public async Task<Response<bool>> CancelBooking(int bookingId)
        {
            if (bookingId == 0) throw new ArgumentNullException(nameof(bookingId));
            var booking = await _unitOfWork.Bookings.GetByIdAsync(bookingId);
            if (booking == null)
            {
                _logger.LogWarning("Cannot cancel booking {BookingId}: booking was not found", bookingId);
                return new Response<bool>(false, "Booking Is null", true);
            }
            if (booking.BookingStatus == BookingStatus.Cancelled)
            {
                _logger.LogWarning("Cannot cancel booking {BookingId}: it is already cancelled", bookingId);
                return new Response<bool>(false, "Booking already cancelled", true);
            }
            if (booking.BookingStatus == BookingStatus.Completed)
            {
                _logger.LogWarning("Cannot cancel booking {BookingId}: it is completed", bookingId);
                return new Response<bool>(false, "Booking Is Completed", true);
            }
            if (booking.CheckIn.Date <= DateTime.UtcNow.Date)
            {
                _logger.LogWarning("Cannot cancel booking {BookingId}: its stay has started", bookingId);
                return new Response<bool>(false, "Booking the hotel has started", true);
            }
            booking.BookingStatus = BookingStatus.Cancelled;
            await _roomBookingService.UpdateRoomStatusAsync(booking.RoomId);
            await _unitOfWork.SaveAsync();
            _logger.LogInformation("Booking {BookingId} cancelled", bookingId);
            return new Response<bool>(true, "Booking Canceled Successfully", false);
        }
        public async Task<Response<List<GetBookingVM>>> GetBookingsByHotel(int hotelId)
        {
            if (hotelId < 0) return new Response<List<GetBookingVM>>(null, "ID isn't assigned", true);
            var bookings = _unitOfWork.Bookings.Query(b => b.Room.HotelId == hotelId, b => b.Include(r => r.Room).ThenInclude(h => h.Hotel)).OrderByDescending(b => b.CreatedOn).ToList();
            if (bookings is null) return new Response<List<GetBookingVM>>(null, "Data is null", true);
            var map = new List<GetBookingVM>();
            foreach (var booking in bookings)
            {
                map.Add(new GetBookingVM
                {
                    BookingStatus = booking.BookingStatus,
                    CheckIn = booking.CheckIn,
                    CheckOut = booking.CheckOut,
                    CreatedOn = booking.CreatedOn,
                    HotelId = booking.Room.HotelId,
                    HotelName = booking.Room.Hotel.Name,
                    Id = booking.Id,
                    ImageURL = booking.Room.ImageURL,
                    PaymentStatus = booking.PaymentStatus,
                    RoomId = booking.RoomId,
                    RoomName = booking.Room.Name,
                    TotalPrice = booking.TotalPrice,
                    UserId = booking.UserId,
                    UserName = _currentUserService.UserName,
                });
            }
            return new Response<List<GetBookingVM>>(map, "Data Retrived Successfully", false);

        }

    }
}
