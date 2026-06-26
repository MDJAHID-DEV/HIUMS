using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Interfaces
{
   public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetAllByPredicateAsync(Func<T, bool> predicate);
        Task<T> GetByIdAsync(string id);
        Task<T> GetByIdAsync(int id);
        Task<T> GetByPredicateAsync(Func<T, bool> predicate);
        Task<int?> GetCountByPredicate(Func<T, bool> predicate);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(T entity);
        Task<bool> DeleteByRangeAsync(List<T> items);
        Task SaveChangesAsync();
        Task Dispose();
    }
}
