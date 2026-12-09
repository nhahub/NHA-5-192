
//namespace Travel_booking_site.DAL.Database;
//public class HotelBookingContext : DbContext
//{
//    public HotelBookingContext(DbContextOptions options) : base(options)
//    {

//    }

//    public DbSet<User> Users { get; set; }
//    public DbSet<Hotel> Hotels { get; set; }
//    public DbSet<Room> Rooms { get; set; }
//    public DbSet<Booking> Bookings { get; set; }
//    public DbSet<Review> Reviews { get; set; }

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        // behavior for decimal mpney
//        modelBuilder.Entity<Room>()
//            .Property(r => r.PricePerNight)
//            .HasPrecision(18, 2);

//        modelBuilder.Entity<Booking>()
//            .Property(b => b.TotalPrice)
//            .HasPrecision(18, 2);

//        // Prevent deleting a Hotel if it has Bookings
//        modelBuilder.Entity<Hotel>()
//            .HasOne(h => h.Owner)
//            .WithMany(u => u.Hotels)
//            .HasForeignKey(h => h.OwnerId)
//            .OnDelete(DeleteBehavior.Restrict);

//        modelBuilder.Entity<Booking>()
//            .HasOne(b => b.User)
//            .WithMany(u => u.Bookings)
//            .HasForeignKey(b => b.UserId)
//            .OnDelete(DeleteBehavior.Restrict);

//        modelBuilder.Entity<Room>()
//                .Property(r => r.RoomType)
//                .HasConversion<string>();

//        modelBuilder.Entity<Room>()
//            .Property(r => r.AvailabilityStatus)
//            .HasConversion<string>();

//        modelBuilder.Entity<Booking>()
//            .Property(b => b.PaymentStatus)
//            .HasConversion<string>();

//        modelBuilder.Entity<Booking>()
//            .Property(b => b.BookingStatus)
//            .HasConversion<string>();

//        modelBuilder.Entity<Wishlist>()
//        .HasIndex(w => new { w.UserId, w.RoomId })
//        .IsUnique();
//    }

//}
