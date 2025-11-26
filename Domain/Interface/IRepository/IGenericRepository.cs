using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace Domain.Interface.IRepository
{
    public interface IGenericRepository<T> where T : class
    {
        // FirsOrDefault is already async in EF Core
        Task<T?> GetAsync(
        Expression<Func<T, bool>> filter,
        Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null);

        Task<List<T>> GetAllAsync(
            Expression<Func<T, bool>>? filter = null,
            Func<IQueryable<T>, IIncludableQueryable<T, object>>? include = null,
            int? pageIndex = null,
            int? pageSize = null);

        Task AddAsync(T entity);

        Task AddRangeAsync(List<T> entities);

        Task RemoveByIdAsync(object id);

        void Update (T entity);

        Task<int> CountAsync();

        Task<bool> ExistsAsync(Expression<Func<T, bool>> filter);
    }
}
