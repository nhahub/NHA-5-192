
namespace Travel_booking_site.BLL.Mapper
{
    public class DomainProfile : Profile
    {
        public DomainProfile()
        {
            CreateMap<CreateHotelVM, Hotel>().ReverseMap();
            CreateMap<GetHotelVM, Hotel>().ReverseMap().ForMember(dest => dest.Image, opt => opt.MapFrom(src => src.ImageURL));
            CreateMap<CreateHotelVM, GetHotelVM>().ReverseMap();
            CreateMap<GetRoomVM, Room>().ReverseMap();
            CreateMap<CreateRoomVM, Room>().ReverseMap();
            CreateMap<GetBookingVM, Booking>().ReverseMap();
            CreateMap<GetReviewVM, Review>().ReverseMap();
            CreateMap<GetBookingVM, Room>().ReverseMap();

        }
    }
}
