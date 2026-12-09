using Travel_booking_site.DAL.Data;
using Travel_booking_site.DAL.Repository.IRepository;
namespace Travel_booking_site.DAL.Repository.Repository
{

    public class UnitOfWork : IUnitOfWork
    {

        // DI For DB
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Hotels = new Repository<Hotel>(_context);
            Rooms = new Repository<Room>(_context);
            Bookings = new Repository<Booking>(_context);
            Reviews = new Repository<Review>(_context);
            Wishlists = new Repository<Wishlist>(_context);

        }


        // Keys
        public IRepository<Hotel> Hotels { get; private set; }


        public IRepository<Room> Rooms { get; private set; }


        public IRepository<Booking> Bookings { get; private set; }


        public IRepository<Review> Reviews { get; private set; }

        public IRepository<Wishlist> Wishlists { get; private set; }




        // Method
        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
