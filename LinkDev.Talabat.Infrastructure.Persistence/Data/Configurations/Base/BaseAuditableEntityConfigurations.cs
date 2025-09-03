using LinkDev.Talabat.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LinkDev.Talabat.Infrastructure.Persistence.Data.Configurations.Base;

public class BaseAuditableEntityConfigurations<TEntity, TKey>
    : BaseEntityConfigurations<TEntity, TKey>
    where TKey : IEquatable<TKey>
    where TEntity : BaseAuditableEntity<TKey>
{
    public override void Configure(EntityTypeBuilder<TEntity> builder)
    {
        base.Configure(builder);
        
        // builder.Property(e => e.CreatedOn).HasDefaultValueSql("GETUTCDATE()");
        // builder.Property(e => e.ModifiedOn).HasComputedColumnSql("GETUTCDATE()");
    }
}