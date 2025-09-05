using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessInCSharp
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly WareHouseDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(WareHouseDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public T Add(T entity)
        {
            _dbSet.Add(entity);
            return entity;
        }

        public T Update(T entity)
        {
            _dbSet.Update(entity);
            return entity;
        }

        public T Get(Guid id)
        {
            return _dbSet.Find(id);
        }

        public IEnumerable<T> All()
        {
            return _dbSet.ToList();
        }

        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _dbSet.Where(predicate).ToList();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
