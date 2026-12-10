using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Tryum.Domain.Products;

namespace Tryum.Infrastructure.Persistence.Configurations;

internal sealed class PriceListConfiguration : IEntityTypeConfiguration<PriceList>
{
    public void Configure(EntityTypeBuilder<PriceList> builder)
    {
        builder.ToTable("price_lists");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(160).IsRequired();
        builder.Property(x => x.IsActive).HasDefaultValue(true);
        builder.Property(x => x.SourceType).HasMaxLength(24).IsRequired();
        builder.Property(x => x.AdjustmentType).HasMaxLength(12).IsRequired();
        builder.Property(x => x.AdjustmentValue).HasPrecision(18, 2);
        builder.Property(x => x.BranchIdsJson).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.CustomerGroupsJson).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.CreatorIdsJson).HasColumnType("jsonb").IsRequired();
        builder.HasIndex(x => new { x.TenantId, x.Name }).IsUnique().HasDatabaseName("ix_price_lists_tenant_name");
        builder.HasMany(x => x.Items).WithOne(x => x.PriceList).HasForeignKey(x => x.PriceListId).OnDelete(DeleteBehavior.Cascade);
    }
}
