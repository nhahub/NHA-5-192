


namespace Travel_booking_site.DAL.Configration
{
    public class BookingConfig : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Property(b => b.Name).IsRequired(false);
        }

    }
}
