using Tryum.Domain.Common;

namespace Tryum.Domain.Products;

public sealed class PriceListItem : AuditableEntity, ITenantOwned
{
    public Guid TenantId { get; set; }
    public Guid PriceListId { get; set; }
    public PriceList PriceList { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public decimal Price { get; set; }
}
