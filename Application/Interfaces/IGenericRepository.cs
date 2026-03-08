using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace Application.Interfaces
{
    public interface IGenericRepository<T, TPrimaryKey>
    {
        Task<IEnumerable<T>> GetAllAsync(
                    Expression<Func<T, bool>> filter = null!,
                    Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null!,
                    Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null!,
                    bool disabledTracking = true, bool isActive = true, bool isDeleted = false);
        IQueryable<T> GetAll(
                    Expression<Func<T, bool>> filter = null!,
                    Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null!,
                    Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null!,
                    bool disabledTracking = true, bool isActive = true, bool isDeleted = false);
        Task<T?> GetAsync(Expression<Func<T, bool>> filter = null!,
                       Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null!,
                       bool disableTracking = true, bool isActive = true, bool isDeleted = false);
        T Get(Expression<Func<T, bool>> filter = null!,
                      Func<IQueryable<T>, IIncludableQueryable<T, object>> include = null!,
                      bool disableTracking = true, bool isActive = true, bool isDeleted = false);
        T Add(T entity);
        void AddRange(IEnumerable<T> entities);
        Task<T> AddAsync(T entity);
        Task AddRangeAsync(IEnumerable<T> entities);
        void Update(T entity);
        void Delete(T entity);
        void DeleteRange(IEnumerable<T> entities);
        Task DeleteRangeByAsync(Expression<Func<T, bool>> filter);
        T GetById(TPrimaryKey id);
        Task<T?> GetByIdAsync(TPrimaryKey id);
        public bool Exists(Expression<Func<T, bool>> filter = null!);
    }
}
