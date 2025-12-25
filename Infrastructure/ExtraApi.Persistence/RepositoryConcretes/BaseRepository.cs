using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ExtraApi.Domain.Interfaces;
using ExtraApi.Contract.RepositoryInterfaces;
using ExtraApi.Persistence.ContextClasses;

namespace ExtraApi.Persistence.RepositoryConcretes
{
    public abstract class BaseRepository<T> : IRepository<T> where T : class, IEntity
    {

        protected readonly MyContext _context;
        protected readonly DbSet<T> _dbSet;

        protected BaseRepository(MyContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task CreateAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            await SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            await SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(T entity)
        {
            entity.DeletedDate = DateTime.Now;
            entity.Status = Domain.Enums.DataStatus.Deleted;
            await SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.Where(x => x.Status != Domain.Enums.DataStatus.Deleted).ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.Where(x => x.Status != Domain.Enums.DataStatus.Deleted).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T oldEntity, T newEntity)
        {
            _dbSet.Entry(oldEntity).CurrentValues.SetValues(newEntity);
            await SaveChangesAsync();
        }

        public IQueryable<T> Where(Expression<Func<T, bool>> exp)
        {
            return _dbSet.Where(exp);
        }
    }
}
