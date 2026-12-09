

namespace Travel_booking_site.DAL.Configration
{
    public class UserConfig : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // With Hotel
            builder.HasMany(u => u.Hotels)
                .WithOne(h => h.Owner)
                .HasForeignKey(h => h.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            // With Booking
            builder.HasMany(u => u.Bookings)
               .WithOne(b => b.User)
               .HasForeignKey(b => b.UserId)
               .OnDelete(DeleteBehavior.Restrict);

            // With Review
            builder.HasMany(u => u.Reviews)
               .WithOne(h => h.User)
               .HasForeignKey(h => h.UserId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
