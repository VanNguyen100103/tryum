using Tryum.Domain.Common;

namespace Tryum.Domain.Products;

public sealed class PriceList : AuditableEntity, ITenantOwned
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTimeOffset StartsAt { get; set; }
    public DateTimeOffset? EndsAt { get; set; }
    public bool IsActive { get; set; } = true;
    public string SourceType { get; set; } = "SalePrice";
    public Guid? SourcePriceListId { get; set; }
    public string AdjustmentType { get; set; } = "Add";
    public decimal AdjustmentValue { get; set; }
    public bool IsPercentage { get; set; }
    public int RoundingUnit { get; set; } = 1;
    public bool AutoUpdateFromSource { get; set; }
    public bool IncludeSourceProducts { get; set; }
    public bool AllowMissingProducts { get; set; } = true;
    public bool WarnOnMissingProducts { get; set; } = true;
    public string BranchIdsJson { get; set; } = "[]";
    public string CustomerGroupsJson { get; set; } = "[]";
    public string CreatorIdsJson { get; set; } = "[]";
    public ICollection<PriceListItem> Items { get; set; } = new List<PriceListItem>();
}
