using Domain.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public sealed class ClaimConfiguration : BaseEntityConfiguration<Claim, long>
    {
        public override void Configure(EntityTypeBuilder<Claim> builder)
        {
            base.Configure(builder);

            builder.ToTable("Claims");
        }
    }
}
