using Microsoft.EntityFrameworkCore;
using projectapi.Models;
using projectapi.Repos;
using System.Linq.Expressions;

namespace projectapi.Repos
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly Mycontext _context;
        private readonly DbSet<T> _dbSet;

        public Repository(Mycontext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<T> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate);
        }

        public async Task<List<T>> FindAllAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        // في IRepository<T>
        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}


