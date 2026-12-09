

namespace Travel_booking_site.DAL.Configration
{
    public class HotelConfig : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.HasMany(navigationExpression: h => h.Rooms)
                .WithOne(navigationExpression: r => r.Hotel)
                .HasForeignKey(foreignKeyExpression: r => r.HotelId)
                .OnDelete(deleteBehavior: DeleteBehavior.Restrict);

            builder.HasMany(navigationExpression: h => h.Reviews)
                .WithOne(navigationExpression: r => r.Hotel)
                .HasForeignKey(foreignKeyExpression: r => r.HotelId)
                .OnDelete(deleteBehavior: DeleteBehavior.Restrict);

        }
    }
}
