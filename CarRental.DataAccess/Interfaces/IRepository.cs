using System;
using System.Collections.Generic;
using System.Text;
using System.Linq.Expressions;

namespace CarRental.DataAccess.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            string? includeProperties = null);

        Task<T?> GetAsync(
            Expression<Func<T, bool>> filter,
            string? includeProperties = null,
            bool tracked = true);

        Task AddAsync(T entity);

        void Remove(T Entity);

        void RemoveRange(IEnumerable<T> entities);

        Task SaveAsync();
    }
}
