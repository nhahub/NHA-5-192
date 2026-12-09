
public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        UserManager<User> userManager, RoleManager<IdentityRole> _roleManager)
    {
        // --------------------------
        // 1) SEED USERS
        // --------------------------
        if (!_roleManager.Roles.Any())
        {
            var adminRole = new IdentityRole { Name = "Admin" };
            await _roleManager.CreateAsync(adminRole);

            var customerRole = new IdentityRole { Name = "Customer" };
            await _roleManager.CreateAsync(customerRole);

            var ownerRole = new IdentityRole { Name = "Owner" };
            await _roleManager.CreateAsync(ownerRole);
        }

        //User admin = null;
        //User owner = null;
        //User customer = null;
        if (!userManager.Users.Any())
        {
            // Admin
            User admin = new User
            {
                Name = "admin1",
                Email = "admin@travel.com",
                NormalizedEmail = "ADMIN@TRAVEL.COM",
                UserName = "admin@travel.com",
                NormalizedUserName = "ADMIN@TRAVEL.COM",
                EmailConfirmed = true,
                CreatedBy = "Admin",
            };
            await userManager.CreateAsync(admin, "Admin@123");
            await userManager.AddToRoleAsync(admin, "Admin");
            // Property Owner
            User owner = new User
            {
                Name = "owner1",
                Email = "owner@travel.com",
                NormalizedEmail = "OWNER@TRAVEL.COM",
                UserName = "owner@travel.com",
                NormalizedUserName = "OWNER@TRAVEL.COM",
                EmailConfirmed = true,
                CreatedBy = "Owner",

            };
            await userManager.CreateAsync(owner, "Owner@123");
            await userManager.AddToRoleAsync(owner, "Owner");

            // Customer
            User customer = new User
            {
                Name = "customer1",
                Email = "customer@travel.com",
                NormalizedEmail = "CUSTOMER@TRAVEL.COM",
                UserName = "customer@travel.com",
                NormalizedUserName = "CUSTOMER@TRAVEL.COM",
                EmailConfirmed = true,
                CreatedBy = "Customer",

            };

            await userManager.CreateAsync(customer, "Customer@123");
            await userManager.AddToRoleAsync(customer, "Customer");

        }
        // Save after users created
        await context.SaveChangesAsync();


        var Owner = await userManager.FindByEmailAsync("owner@travel.com");
        var Admin = await userManager.FindByEmailAsync("admin@travel.com");
        var Customer = await userManager.FindByEmailAsync("customer@travel.com");
        if (Owner == null)
            throw new Exception("Owner user is still NULL! Cannot seed hotels.");

        if (Admin == null)
            throw new Exception("Admin user is still NULL!");

        if (Customer == null)
            throw new Exception("Customer user is still NULL!");



        // --------------------------
        // 2) SEED HOTELS
        // --------------------------
        if (!context.Hotels.Any())
        {
            context.Hotels.AddRange(
                new Hotel
                {
                    OwnerId = Owner.Id,
                    Name = "Sunset Beach Hotel",
                    City = "Hurghada",
                    Address = "Beach Road",
                    Description = "Beautiful seaside hotel",
                    StarRating = 5,
                    ImageURL = "/images/hotels/sunset.jpg",
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = Owner.Name,

                },
                new Hotel
                {
                    OwnerId = Owner.Id,
                    Name = "Mountain View Resort",
                    City = "Dahab",
                    Address = "Mountain Road 4",
                    Description = "Calm and peaceful mountain resort",
                    StarRating = 4,
                    ImageURL = "/images/hotels/mountain.jpg",
                    IsActive = true,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = Owner.Name,

                }
            );
            await context.SaveChangesAsync();
        }

        // --------------------------
        // 3) SEED ROOMS
        // --------------------------
        if (!context.Rooms.Any())
        {
            context.Rooms.AddRange(
                new Room
                {
                    HotelId = 1,
                    Name = "Room1",
                    RoomType = RoomType.Single,
                    Capacity = 1,
                    PricePerNight = 50,
                    AvailabilityStatus = AvailabilityStatus.Available,
                    ImageURL = "room-1.webp",
                    CreatedBy = Owner.Name,
                },
                new Room
                {
                    HotelId = 2,
                    Name = "Room2",
                    RoomType = RoomType.Double,
                    Capacity = 2,
                    PricePerNight = 80,
                    AvailabilityStatus = AvailabilityStatus.Available,
                    ImageURL = "room-3.webp",
                    CreatedBy = Owner.Name,

                },
                new Room
                {
                    HotelId = 1,
                    Name = "Room3",
                    RoomType = RoomType.Suite,
                    Capacity = 4,
                    PricePerNight = 150,
                    AvailabilityStatus = AvailabilityStatus.Available,
                    ImageURL = "room-5.webp",
                    CreatedBy = Owner.Name,
                }
            );
            await context.SaveChangesAsync();
        }

        // --------------------------
        // 4) SEED BOOKINGS
        // --------------------------
        if (!context.Bookings.Any())
        {
            context.Bookings.AddRange(
                new Booking
                {
                    UserId = Customer.Id,
                    RoomId = 1,
                    CheckIn = DateTime.UtcNow.AddDays(2),
                    CheckOut = DateTime.UtcNow.AddDays(5),
                    TotalPrice = 150,
                    PaymentStatus = PaymentStatus.Paid,
                    BookingStatus = BookingStatus.Confirmed,
                    CreatedBy = Customer.Name,

                }
            );
            await context.SaveChangesAsync();
        }

        // --------------------------
        // 5) SEED REVIEWS
        // --------------------------
        if (!context.Reviews.Any())
        {
            context.Reviews.AddRange(
                new Review
                {
                    HotelId = 1,
                    UserId = Customer.Id,
                    Rating = 5,
                    Comment = "Amazing hotel with great service!",
                    IsApproved = true,
                    CreatedOn = DateTime.UtcNow,
                    CreatedBy = Customer.Name,

                }
            );
            await context.SaveChangesAsync();
        }
    }
}
