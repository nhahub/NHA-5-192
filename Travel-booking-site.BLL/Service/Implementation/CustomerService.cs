
namespace Travel_booking_site.BLL.Service.Implementation
{
    public class CustomerService : ICustomerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(IUnitOfWork unitOfWork, ILogger<CustomerService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Response<List<GetRoomVM>>> SearchRoomsAsync(RoomSearchVM search)
        {
            try
            {
                if (search.CheckInDate.HasValue && search.CheckOutDate.HasValue)
                {
                    if (search.CheckInDate >= search.CheckOutDate)
                    {
                        _logger.LogWarning("Room search rejected because check-out is not after check-in");
                        return new Response<List<GetRoomVM>>(
                            null,
                            "Check-out date must be after check-in date.",
                            true
                        );
                    }
                }

                var query = _unitOfWork.Rooms.GetQueryable()
                    .Include(r => r.Hotel)
                    .Include(r => r.Bookings)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(search.Location))
                {
                    query = query.Where(r => r.Hotel.City.Contains(search.Location));
                }

                query = query.Where(r => r.Capacity >= search.NumberOfOccupants);

                if (search.CheckInDate.HasValue && search.CheckOutDate.HasValue)
                {
                    var start = search.CheckInDate.Value;
                    var end = search.CheckOutDate.Value;

                    query = query.Where(r => !r.Bookings.Any(b =>
                        b.BookingStatus != BookingStatus.Cancelled &&
                        start < b.CheckOut &&
                        end > b.CheckIn
                    ));
                }

                List<GetRoomVM>? rooms = await query.Select(r => new GetRoomVM
                {
                    ID = r.Id,
                    //HotelName = r.Hotel.Name ?? "Unknown",
                    //City = r.Hotel.City ?? "",
                    Name = r.Name ?? "Standard Room",
                    PricePerNight = r.PricePerNight,
                    ImageURL = r.ImageURL ?? "",
                    Capacity = r.Capacity,
                    //HotelRating = r.Hotel.StarRating
                    HotelId = r.HotelId,
                    AvailabilityStatus = r.AvailabilityStatus,
                    RoomType = r.RoomType,
                }).ToListAsync();

                _logger.LogInformation("Room search completed with {ResultCount} results", rooms.Count);
                return new Response<List<GetRoomVM>>(
                    rooms, "Success", false
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Room search failed");
                return new Response<List<GetRoomVM>>(
                    null, ex.Message, true
                );
            }
        }
    }
}