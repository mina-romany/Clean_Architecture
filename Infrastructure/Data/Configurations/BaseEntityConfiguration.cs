using Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public abstract class BaseEntityConfiguration<TEntity, TKey> : IEntityTypeConfiguration<TEntity> where TEntity : BaseEntity<TKey>
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.HasKey(f => f.Id);

            builder.Property(f => f.CreatedBy)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(f => f.UpdatedBy)
                   .HasMaxLength(100);

            builder.Property(f => f.DeletedBy)
                   .HasMaxLength(100);

            builder.HasQueryFilter(f => !f.IsDeleted);

            builder.HasIndex(r => r.IsDeleted)
                   .HasFilter("IsDeleted = 0");
        }
    }
}