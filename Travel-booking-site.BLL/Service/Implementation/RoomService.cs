
namespace Travel_booking_site.BLL.Service.Implementation
{
    public class RoomService : IRoomService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUserService;
        private readonly IRoomBookingService _roomBookingService;
        private readonly ILogger<RoomService> _logger;

        public RoomService(IUnitOfWork unitOfWork, IMapper mapper, ICurrentUserService currentUserService, IRoomBookingService roomBookingService, ILogger<RoomService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _currentUserService = currentUserService;
            _roomBookingService = roomBookingService;
            _logger = logger;
        }
        public async Task<GetRoomVM> AddRoom(CreateRoomVM model)
        {
            if (model.Image is null)
            {
                _logger.LogWarning("Room creation rejected because no image was supplied");
                throw new Exception();
            }
            string image = null;
            if (model.Image != null)
            {
                image = Upload.UploadFile("assets/img/hotel", model.Image);
            }
            Room room = _mapper.Map<Room>(model);
            room.ImageURL = image;
            room.CreatedBy = _currentUserService.UserName ?? "System";
            //room.HotelId = model.HotelId;
            var roomAdded = await _unitOfWork.Rooms.AddAsync(room);
            await _unitOfWork.SaveAsync();
            _logger.LogInformation("Room {RoomId} created for hotel {HotelId}", roomAdded.Id, roomAdded.HotelId);
            return _mapper.Map<GetRoomVM>(roomAdded);
        }

        public async Task<Response<bool>> ChangeRoomStatusAsync(int roomId)
        {
            return await _roomBookingService.ChangeRoomStatusAsync(roomId);
        }

        public async Task<Response<bool>> DeleteRoom(int id)
        {
            if (id == 0)
            {
                _logger.LogWarning("Room deletion rejected because no room ID was supplied");
                return new Response<bool>(false, "Id not assigned", true);
            }
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            if (room == null)
            {
                _logger.LogWarning("Cannot delete room {RoomId}: room was not found", id);
                return new Response<bool>(false, "Data Is Null", true);
            }
            if (room.AvailabilityStatus == AvailabilityStatus.Booked)
            {
                _logger.LogWarning("Cannot delete room {RoomId}: it has an active booking", id);
                return new Response<bool>(false, "The room is booked", true);
            }
            _unitOfWork.Rooms.Remove(room);
            await _unitOfWork.SaveAsync();
            _logger.LogInformation("Room {RoomId} deleted", id);
            return new Response<bool>(true, "Data Removed Successfully", false);
        }

        public async Task<Response<bool>> EditRoom(int id, EditRoomVM model)
        {
            if (id == 0)
            {
                _logger.LogWarning("Room update rejected because no room ID was supplied");
                return new Response<bool>(false, "Id Isn't Assigned", true);
            }
            Room? room = await _unitOfWork.Rooms.GetByIdAsync(id);
            if (room is null)
            {
                _logger.LogWarning("Cannot update room {RoomId}: room was not found", id);
                return new Response<bool>(false, "Data Is Null", true);
            }
            string img = null;
            if (model.Image is not null)
            {
                img = Upload.UploadFile("assets/img/hotel", model.Image);
            }
            room.ImageURL = img ?? room.ImageURL;
            room.UpdatedOn = DateTime.Now;
            room.UpdatedBy = _currentUserService.UserName;
            room.PricePerNight = model.PricePerNight ?? room.PricePerNight;
            room.AvailabilityStatus = model.AvailabilityStatus ?? room.AvailabilityStatus;
            room.Capacity = model.Capacity ?? room.Capacity;
            room.Name = model.Name ?? room.Name;
            room.RoomType = model.RoomType ?? room.RoomType;

            _unitOfWork.Rooms.Update(room);
            await _unitOfWork.SaveAsync();
            _logger.LogInformation("Room {RoomId} updated", id);
            return new Response<bool>(true, "Data Updated Successfully", false);

        }

        public async Task<Response<List<GetRoomVM>>> GetAllRooms()
        {
            var rooms = await _unitOfWork.Rooms.GetAllAsync();
            if (rooms is null) return new Response<List<GetRoomVM>>(null, "An Error Ocured", true);

            var map = _mapper.Map<List<GetRoomVM>>(rooms);
            return new Response<List<GetRoomVM>>(map, "Data Retrived Successfully", false);

        }

        public async Task<Response<GetRoomVM>> GetRoomById(int id)
        {
            if (id < 1) throw new ArgumentOutOfRangeException();
            var room = await _unitOfWork.Rooms.GetByIdAsync(id);
            room = await _roomBookingService.UpdateRoomStatusAsync(id); // Update Room Status
            Response<GetBookingVM> booking = await _roomBookingService.GetBookingsByRoomId(id);

            if (room == null) return new Response<GetRoomVM>(null, "Data Not Found", true);
            var mapp = _mapper.Map<GetRoomVM>(room);
            if (booking.result is not null)
            {
                mapp.CheckOut = booking.result.CheckOut;
                mapp.CheckIn = booking.result.CheckIn;
                mapp.IsBooked = true;
                var user = await _currentUserService.GetExtrnalUser(booking.result.UserId);
                mapp.BookedByEmail = user.Email;
                mapp.BookedByName = user.Name;
                mapp.BookedById = user.Id;
                mapp.IsYourBooked = (_currentUserService.UserId == user.Id) ? true : false;
            }

            return new Response<GetRoomVM>(mapp, "Data Retrived Successfully", false);

        }

        public async Task<Response<List<GetRoomVM>>> GetRoomsByHotel(int hotelId)
        {
            if (hotelId < 1) throw new ArgumentOutOfRangeException();
            var rooms = _unitOfWork.Rooms.Query(r => r.HotelId == hotelId).ToList();
            if (rooms is null) return new Response<List<GetRoomVM>>(null, "no Data Founded", true);
            for (int i = 0; i < rooms.Count; i++) // Update Room Status
            {
                rooms[i] = await _roomBookingService.UpdateRoomStatusAsync(rooms[i].Id);
            }
            var map = _mapper.Map<List<GetRoomVM>>(rooms);
            return new Response<List<GetRoomVM>>(map, "data Retrived Successfully", false);

        }
    }
}
