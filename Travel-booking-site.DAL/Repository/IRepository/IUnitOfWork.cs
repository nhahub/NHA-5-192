
namespace Travel_booking_site.DAL.Repository.IRepository
{
    public interface IUnitOfWork : IDisposable
    {
        // Keys
        IRepository<Hotel> Hotels { get; }
        IRepository<Room> Rooms { get; }
        IRepository<Booking> Bookings { get; }
        IRepository<Review> Reviews { get; }
        IRepository<Wishlist> Wishlists { get; }

        // Methods
        Task<int> SaveAsync();
    }
}
