

namespace Travel_booking_site.DAL.Data
{
    public class AppDbContext : IdentityDbContext<User>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Hotel> Hotels { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Room>()
                .Property(r => r.RoomType)
                .HasConversion<string>();

            builder.Entity<Room>()
                .Property(r => r.AvailabilityStatus)
                .HasConversion<string>();

            builder.Entity<Booking>()
                .Property(b => b.PaymentStatus)
                .HasConversion<string>();

            builder.Entity<Booking>()
                .Property(b => b.BookingStatus)
                .HasConversion<string>();

            builder.ApplyConfiguration(new HotelConfig());
            builder.ApplyConfiguration(new ReviewConfig());
            builder.ApplyConfiguration(new BookingConfig());
            builder.ApplyConfiguration(new RoomConfig());
            builder.ApplyConfiguration(new UserConfig());
            builder.Entity<Wishlist>()
        .HasIndex(w => new { w.UserId, w.RoomId })
        .IsUnique();

        }
    }
}
