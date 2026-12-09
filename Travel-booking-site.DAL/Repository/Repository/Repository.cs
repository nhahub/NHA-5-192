using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Travel_booking_site.DAL.Data;
using Travel_booking_site.DAL.Repository.IRepository;

namespace Travel_booking_site.DAL.Repository.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _db;
        private readonly DbSet<T> _dbSet;

        public Repository(AppDbContext db)
        {
            _db = db;
            _dbSet = _db.Set<T>();
        }

        // --- 1. Async Methods (Must use 'await') ---

        public async Task<T> AddAsync(T entity)
        {
            // FIX: Added 'await' to suppress warning
            await _dbSet.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            // FIX: Added 'await'
            return await _dbSet.ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            // FIX: Added 'await' and return type matches T?
            return await _dbSet.FindAsync(id);
        }

        public async Task SaveChangesAsync()
        {
            // FIX: Added 'await'
            await _db.SaveChangesAsync();
        }

        // --- 2. Synchronous Methods (No 'async' keyword needed) ---

        public IQueryable<T> GetQueryable()
        {
            return _dbSet.AsQueryable();
        }

        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        public IQueryable<T> Query(Expression<Func<T, bool>>? predicate = null,
                                   Func<IQueryable<T>, IQueryable<T>>? include = null)
        {
            IQueryable<T> query = _dbSet;

            if (predicate != null)
                query = query.Where(predicate);

            if (include != null)
                query = include(query);

            return query;
        }
    }
}