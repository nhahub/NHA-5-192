namespace Travel_booking_site_Shared.Enums
{
    public enum UserRole
    {
        Admin,
        Customer,
        Owner
    }

    public enum RoomType
    {
        Single,
        Double,
        Suite
    }

    public enum AvailabilityStatus
    {
        Available,
        Booked
    }

    public enum PaymentStatus
    {
        Pending,
        Paid
    }

    public enum BookingStatus
    {
        Confirmed,
        Completed,
        Cancelled
    }
}