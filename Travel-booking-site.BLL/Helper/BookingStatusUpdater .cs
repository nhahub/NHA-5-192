using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Travel_booking_site.BLL.Service.Interface;
using Travel_booking_site.DAL.Data;
using Travel_booking_site_Shared.Enums;

namespace Travel_booking_site.BLL.Helper
{
    public class BookingStatusUpdater : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        public BookingStatusUpdater(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await UpdateBookingsAsync();
                await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
            }
        }

        private async Task UpdateBookingsAsync()
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var roomBookingService =
        scope.ServiceProvider.GetRequiredService<IRoomBookingService>();

            var today = DateTime.UtcNow.Date;

            var expiredBookings =  db.Bookings
                .Where(b =>
                    b.BookingStatus == BookingStatus.Confirmed &&
                    b.CheckOut < today)
                .ToList();

            foreach (var booking in expiredBookings)
            {
                await roomBookingService.UpdateRoomStatusAsync(booking.RoomId);
                booking.BookingStatus = BookingStatus.Completed;
            }

            await db.SaveChangesAsync();
        }
    }

}
