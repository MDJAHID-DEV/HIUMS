using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _context;
        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<T> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await SaveChangesAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(T entity)
        {
            try
            {
                _context.Set<T>().Remove(entity);
                await SaveChangesAsync();
                return true;
            }
            catch { return false; }

        }

        public async Task<bool> DeleteByRangeAsync(List<T> items)
        {
            try
            {
                _context.Set<T>().RemoveRange(items);
                await SaveChangesAsync();
                return true;
            }
            catch { return false; }

            }

        public async Task Dispose()
        {
            await _context.DisposeAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            try
            {
                return await _context.Set<T>().ToListAsync();
            }
            catch { return null; }
        }

        public async Task<IEnumerable<T>> GetAllByPredicateAsync(Func<T, bool> predicate)
        {
            try
            {
                return await Task.Run(() => _context.Set<T>().Where(predicate).ToList());
            }
            catch { return null; }
        }

        public async Task<T> GetByIdAsync(string id)
        {
            try
            {
                return await _context.Set<T>().FindAsync(id);
            }
            catch { return null; }
        }
        public async Task<T> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Set<T>().FindAsync(id);
            }
            catch { return null; }
        }

        public async Task<T> GetByPredicateAsync(Func<T, bool> predicate)
        {
            try
            {
                return await _context.Set<T>().FindAsync(predicate);
            }
            catch { return null; }
        }
        public async Task<int?> GetCountByPredicate(Func<T, bool> predicate)
        {
            try
            {
                return await Task.Run(() => _context.Set<T>().Where(predicate).Count());
            }
            catch
            {
                return null;
            }
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            await SaveChangesAsync();
            return entity;
        }
    }
}
