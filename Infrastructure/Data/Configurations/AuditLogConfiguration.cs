using Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(a => a.Id);

            builder.Property(x => x.TableName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(x => x.Operation)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(x => x.PrimaryKey)
                   .IsRequired()
                   .HasMaxLength(100);
        }
    }
}