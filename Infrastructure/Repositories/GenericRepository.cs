using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using System.Reflection;

namespace Infrastructure.Repositories
{
    public class GenericRepository<T, TPrimaryKey> : IGenericRepository<T, TPrimaryKey> where T : class
    {
        private readonly ApplicationDbContext _context;
        internal DbSet<T> dbSet;
        private PropertyInfo[] PropertyInfos;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            dbSet = _context.Set<T>();
            PropertyInfos = typeof(T).GetProperties();
        }

        public T Add(T entity)
        {
            dbSet.Add(entity);
            return entity;
        }

        public async Task<T> AddAsync(T entity)
        {
            await dbSet.AddAsync(entity);
            return entity;
        }

        public void AddRange(IEnumerable<T> entities)
        {
            dbSet.AddRange(entities);
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await dbSet.AddRangeAsync(entities);
        }

        public void Delete(T entity)
        {
            dbSet.Remove(entity);
        }

        public void DeleteRange(IEnumerable<T> entities)
        {
            dbSet.RemoveRange(entities);
        }

        public async Task DeleteRangeByAsync(Expression<Func<T, bool>> filter)
        {
            await dbSet.Where(filter).ExecuteDeleteAsync();
        }

        public T Get(Expression<Func<T, bool>> filter = null!, Func<IQueryable<T>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<T, object>> include = null!, bool disableTracking = true, bool isActive = true, bool isDeleted = false)
        {
            IQueryable<T> query = dbSet;
            if (disableTracking) query = query.AsNoTracking();
            if (filter is not null) query = query.Where(filter);
            if (include is not null) query = include(query);
            foreach (PropertyInfo pInfo in PropertyInfos)
            {
                if (pInfo.Name == "IsDeleted")
                    query = query.ToList().Where(x => x.GetType().GetProperty(pInfo.Name)!.GetValue(x)!.Equals(isDeleted)).AsQueryable();
                if (pInfo.Name == "IsActive")
                    query = query.ToList().Where(x => x.GetType().GetProperty(pInfo.Name)!.GetValue(x)!.Equals(isActive)).AsQueryable();
            }
            return query.FirstOrDefault()!;
        }

        public IQueryable<T> GetAll(Expression<Func<T, bool>> filter = null!, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null!, Func<IQueryable<T>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<T, object>> include = null!, bool disabledTracking = true, bool isActive = true, bool isDeleted = false)
        {
            IQueryable<T> query = dbSet;
            if (disabledTracking) query = query.AsNoTracking();
            if (filter is not null) query = query.Where(filter);
            if (include is not null) query = include(query);

            if (orderBy is not null)
                return orderBy(query);
            else
                return query;
        }

        public async Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> filter = null!, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null!, Func<IQueryable<T>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<T, object>> include = null!, bool disabledTracking = true, bool isActive = true, bool isDeleted = false)
        {
            IQueryable<T> query = dbSet;
            if (disabledTracking) query = query.AsNoTracking();
            if (filter is not null) query = query.Where(filter);
            if (include is not null) query = include(query);
            foreach (PropertyInfo pInfo in PropertyInfos)
            {
                if (pInfo.Name == "IsDeleted")
                    query = query.ToList().Where(x => x.GetType().GetProperty(pInfo.Name)!.GetValue(x)!.Equals(isDeleted)).AsQueryable();
                if (pInfo.Name == "IsActive")
                    query = query.ToList().Where(x => x.GetType().GetProperty(pInfo.Name)!.GetValue(x)!.Equals(isActive)).AsQueryable();
            }
            if (orderBy is not null)
                return await orderBy(query).ToListAsync();
            else
                return await query.ToListAsync();
        }

        public async Task<T?> GetAsync(Expression<Func<T, bool>> filter = null!, Func<IQueryable<T>, Microsoft.EntityFrameworkCore.Query.IIncludableQueryable<T, object>> include = null!, bool disableTracking = true, bool isActive = true, bool isDeleted = false)
        {
            IQueryable<T> query = dbSet.AsQueryable();
            if (disableTracking) query = query.AsNoTracking();
            if (filter is not null) query = query.Where(filter);
            if (include is not null) query = include(query);
            foreach (PropertyInfo pInfo in PropertyInfos)
            {
                if (pInfo.Name == "IsDeleted")
                    query = query.ToList().Where(x => x.GetType().GetProperty(pInfo.Name)!.GetValue(x)!.Equals(false)).AsQueryable();
                if (pInfo.Name == "IsActive")
                    query = query.ToList().Where(x => x.GetType().GetProperty(pInfo.Name)!.GetValue(x)!.Equals(true)).AsQueryable();
            }
            return await query.FirstOrDefaultAsync();
        }

        public T GetById(TPrimaryKey id)
        {
            return dbSet.Find(id)!;
        }

        public async Task<T?> GetByIdAsync(TPrimaryKey id)
        {
            return await dbSet.FindAsync(id);
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
        }

        public bool Exists(Expression<Func<T, bool>> filter = null!)
        {
            return dbSet.Any(filter);
        }
    }
}