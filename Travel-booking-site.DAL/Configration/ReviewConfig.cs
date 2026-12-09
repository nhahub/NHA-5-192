

namespace Travel_booking_site.DAL.Configration
{
    public class ReviewConfig : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.Property(b => b.Name).IsRequired(false);
        }
    }
}
