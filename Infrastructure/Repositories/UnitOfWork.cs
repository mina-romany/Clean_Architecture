using Application.Interfaces;
using Domain.Entites;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<UnitOfWork> _logger;
        private bool disposedValue;

        public UnitOfWork(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor, ILogger<UnitOfWork> logger)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
                disposedValue = true;
            }
        }

        public IGenericRepository<T, TPrimaryKey> GenericRepository<T, TPrimaryKey>() where T : class
        {
            return new GenericRepository<T, TPrimaryKey>(_context);
        }

        public int Save()
        {
            AddAuditLogs();
            SetAudit();
            return _context.SaveChanges();
        }

        public async Task<int> SaveAsync()
        {
            AddAuditLogs();
            SetAudit();
            return await _context.SaveChangesAsync();
        }

        private void SetAudit()
        {
            #region Get all entities
            var entites_long = _context.ChangeTracker.Entries<BaseEntity<long>>().ToList();
            var entites_int = _context.ChangeTracker.Entries<BaseEntity<int>>().ToList();
            var entites_guid = _context.ChangeTracker.Entries<BaseEntity<Guid>>().ToList();
            #endregion

            #region set data field for audit columns
            int userId = GetCurrentUserId();
            #endregion

            #region ForEach loop for all entities by keys <int, long>
            entites_int.ForEach(entity =>
            {
                switch (entity.State)
                {
                    case EntityState.Added:
                        entity.Entity.CreatedDate = DateTime.Now;
                        entity.Entity.CreatedBy = userId.ToString();
                        entity.Entity.IsActive = true;
                        entity.Entity.IsDeleted = false;
                        break;

                    case EntityState.Modified:
                        entity.Entity.UpdateDate = DateTime.Now;
                        entity.Entity.UpdatedBy = userId.ToString();
                        break;

                    case EntityState.Deleted:
                        entity.State = EntityState.Modified;
                        entity.Entity.DeletedDate = DateTime.Now;
                        entity.Entity.DeletedBy = userId.ToString();
                        entity.Entity.IsDeleted = true;
                        break;
                }
            });

            entites_long.ForEach(entity =>
            {
                switch (entity.State)
                {
                    case EntityState.Added:
                        entity.Entity.CreatedDate = DateTime.Now;
                        entity.Entity.CreatedBy = userId.ToString();
                        entity.Entity.IsActive = true;
                        entity.Entity.IsDeleted = false;
                        break;

                    case EntityState.Modified:
                        entity.Entity.UpdateDate = DateTime.Now;
                        entity.Entity.UpdatedBy = userId.ToString();
                        break;

                    case EntityState.Deleted:
                        entity.State = EntityState.Modified;
                        entity.Entity.DeletedDate = DateTime.Now;
                        entity.Entity.DeletedBy = userId.ToString();
                        entity.Entity.IsDeleted = true;
                        break;
                }
            });

            entites_guid.ForEach(entity =>
            {
                switch (entity.State)
                {
                    case EntityState.Added:
                        entity.Entity.CreatedDate = DateTime.Now;
                        entity.Entity.CreatedBy = userId.ToString();
                        entity.Entity.IsActive = true;
                        entity.Entity.IsDeleted = false;
                        break;

                    case EntityState.Modified:
                        entity.Entity.UpdateDate = DateTime.Now;
                        entity.Entity.UpdatedBy = userId.ToString();
                        break;

                    case EntityState.Deleted:
                        entity.State = EntityState.Modified;
                        entity.Entity.DeletedDate = DateTime.Now;
                        entity.Entity.DeletedBy = userId.ToString();
                        entity.Entity.IsDeleted = true;
                        break;
                }
            });
            #endregion
        }

        private void AddAuditLogs()
        {
            //ChangeTracker.DetectChanges();
            int userId = GetCurrentUserId();

            var auditEntries = new List<AuditLog>();

            foreach (var entry in _context.ChangeTracker.Entries())
            {
                if (entry.Entity is AuditLog ||
                    entry.State == EntityState.Detached ||
                    entry.State == EntityState.Unchanged)
                    continue;

                var tableName = entry.Metadata.GetTableName();
                var operation = entry.State.ToString();

                // 🔑 Extract Primary Key
                var primaryKey = entry.Properties
                    .Where(p => p.Metadata.IsPrimaryKey())
                    .ToDictionary(
                        p => p.Metadata.Name,
                        p => entry.State == EntityState.Deleted
                                ? p.OriginalValue
                                : p.CurrentValue
                    );

                string recordData = string.Empty;
                string changedColumns = string.Empty;

                switch (entry.State)
                {
                    case EntityState.Added:
                        recordData = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                        changedColumns = string.Join(", ",
                            entry.Properties.Select(p => p.Metadata.Name));
                        break;

                    case EntityState.Modified:
                        recordData = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                        changedColumns = string.Join(", ",
                            entry.Properties
                                .Where(p => p.IsModified)
                                .Select(p => p.Metadata.Name));
                        break;

                    case EntityState.Deleted:
                        recordData = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                        changedColumns = string.Join(", ",
                            entry.Properties.Select(p => p.Metadata.Name));
                        break;
                }

                auditEntries.Add(new AuditLog
                {
                    TableName = tableName,
                    Operation = operation,
                    RecordData = recordData,
                    PrimaryKey = JsonSerializer.Serialize(primaryKey),
                    ChangedColumns = changedColumns,
                    UserId = userId,
                });
            }

            _context.AuditLogs.AddRange(auditEntries);
        }

        private int GetCurrentUserId()
        {
            int userId = -1;
            try
            {
                var user = _httpContextAccessor.HttpContext?.User;
                userId = Convert.ToInt32(_httpContextAccessor?.HttpContext?.User.Claims.FirstOrDefault()!.Value);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error retrieving user ID from claims.");
            }

            return userId;
        }
    }
}
