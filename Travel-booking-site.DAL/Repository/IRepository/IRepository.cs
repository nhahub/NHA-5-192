using System.Linq.Expressions;

namespace Travel_booking_site.DAL.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        IQueryable<T> Query(Expression<Func<T, bool>>? predicate = null,
                   Func<IQueryable<T>, IQueryable<T>>? include = null);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        Task SaveChangesAsync();
        IQueryable<T> GetQueryable();
    }

}
