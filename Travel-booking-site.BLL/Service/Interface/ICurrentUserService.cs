
namespace Travel_booking_site.BLL.Service.Interface
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
        string? UserEmail { get; }
        bool IsAuthenticated { get; }
        string? UserName { get; }
        Task<User?> GetUser();
        Task<User?> GetExtrnalUser(string id);
    }

}
