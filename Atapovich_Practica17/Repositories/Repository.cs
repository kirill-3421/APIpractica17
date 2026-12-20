using Atapovich_Practica17.Data;
using Microsoft.EntityFrameworkCore;

namespace Atapovich_Practica17.Repositories
{
    /// <summary>
    /// обобщённая реализация репозитория для работы с сущностями
    /// </summary>
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AppDbContext _db;
        protected readonly DbSet<T> _set;

        public Repository(AppDbContext db)
        {
            _db = db;
            _set = db.Set<T>();
        }

        public virtual async Task<IEnumerable<T>> GetAllAsync() =>
            await _set.AsNoTracking().ToListAsync();

        public virtual async Task<T?> GetByIdAsync(int id) =>
            await _set.FindAsync(id);

        public virtual async Task<T> AddAsync(T entity)
        {
            await _set.AddAsync(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public virtual async Task UpdateAsync(T entity)
        {
            _set.Update(entity);
            await _db.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            _set.Remove(entity);
            await _db.SaveChangesAsync();
        }

        /// <summary>
        /// проверить, существует ли сущность с таким айди
        /// </summary>
        public virtual async Task<bool> ExistsAsync(int id) =>
            await _set.FindAsync(id) is not null;
    }

}
