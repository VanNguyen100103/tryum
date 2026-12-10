using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Tryum.Application.Common.Security;
using Tryum.Domain.Products;
using Tryum.Infrastructure.Persistence;

namespace Tryum.Api.Endpoints;

public static class PriceListEndpoints
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public static IEndpointRouteBuilder MapPriceListEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/price-lists").WithTags("Price lists")
            .RequireAuthorization(AuthorizationPolicies.OwnerOrManager);

        group.MapGet("", async (ApplicationDbContext db, CancellationToken ct) =>
        {
            var now = DateTimeOffset.UtcNow;
            var entities = await db.PriceLists.AsNoTracking().Include(x => x.Items).OrderBy(x => x.Name).ToListAsync(ct);
            var lists = entities.Select(x => new
            {
                x.Id,
                x.Name,
                x.StartsAt,
                x.EndsAt,
                x.IsActive,
                x.SourceType,
                x.SourcePriceListId,
                x.AdjustmentType,
                x.AdjustmentValue,
                x.IsPercentage,
                x.RoundingUnit,
                x.AutoUpdateFromSource,
                x.IncludeSourceProducts,
                x.AllowMissingProducts,
                x.WarnOnMissingProducts,
                BranchIds = JsonSerializer.Deserialize<Guid[]>(x.BranchIdsJson, JsonOptions) ?? [],
                CustomerGroups = JsonSerializer.Deserialize<string[]>(x.CustomerGroupsJson, JsonOptions) ?? [],
                CreatorIds = JsonSerializer.Deserialize<Guid[]>(x.CreatorIdsJson, JsonOptions) ?? [],
                ItemCount = x.Items.Count,
                Status = !x.IsActive ? "Inactive" : x.StartsAt > now ? "Scheduled" : x.EndsAt < now ? "Expired" : "Active",
            }).ToList();
            return Results.Ok(lists);
        }).WithSummary("Danh sách bảng giá của cửa hàng hiện tại");

        group.MapPost("", async (PriceListRequest request, ApplicationDbContext db, CancellationToken ct) =>
        {
            var invalid = Validate(request);
            if (invalid is not null) return Results.BadRequest(new { message = invalid });
            if (request.SourceType == "PriceList" && (request.SourcePriceListId is null
                || !await db.PriceLists.AnyAsync(x => x.Id == request.SourcePriceListId, ct)))
                return Results.BadRequest(new { message = "Bảng giá nguồn không tồn tại." });
            var name = request.Name.Trim();
            if (await db.PriceLists.AnyAsync(x => x.Name == name, ct))
                return Results.Conflict(new { message = "Tên bảng giá đã được sử dụng." });
            var list = new PriceList();
            Apply(list, request, name);
            db.PriceLists.Add(list);
            if (request.IncludeSourceProducts)
            {
                var products = await db.Products.AsNoTracking().ToListAsync(ct);
                var sourcePrices = await GetSourcePrices(db, request.SourceType, request.SourcePriceListId, products, ct);
                foreach (var product in products)
                    if (sourcePrices.TryGetValue(product.Id, out var source))
                        list.Items.Add(new PriceListItem
                        {
                            TenantId = product.TenantId,
                            ProductId = product.Id,
                            Price = Calculate(source, list)
                        });
            }
            await db.SaveChangesAsync(ct);
            return Results.Created($"/api/v1/price-lists/{list.Id}", new { list.Id, list.Name });
        }).WithSummary("Tạo bảng giá và tùy chọn khởi tạo từ bảng giá nguồn");

        group.MapPut("/{priceListId:guid}", async (Guid priceListId, PriceListRequest request,
            ApplicationDbContext db, CancellationToken ct) =>
        {
            var list = await db.PriceLists.FirstOrDefaultAsync(x => x.Id == priceListId, ct);
            if (list is null) return Results.NotFound();
            var invalid = Validate(request);
            if (invalid is not null) return Results.BadRequest(new { message = invalid });
            var name = request.Name.Trim();
            if (await db.PriceLists.AnyAsync(x => x.Name == name && x.Id != list.Id, ct))
                return Results.Conflict(new { message = "Tên bảng giá đã được sử dụng." });
            if (request.SourceType == "PriceList" && (request.SourcePriceListId is null
                || request.SourcePriceListId == list.Id
                || !await db.PriceLists.AnyAsync(x => x.Id == request.SourcePriceListId, ct)))
                return Results.BadRequest(new { message = "Bảng giá nguồn không hợp lệ." });
            Apply(list, request, name);
            await db.SaveChangesAsync(ct);
            return Results.NoContent();
        }).WithSummary("Cập nhật thông tin và phạm vi áp dụng của bảng giá");

        group.MapDelete("/{priceListId:guid}", async (Guid priceListId, ApplicationDbContext db, CancellationToken ct) =>
        {
            var list = await db.PriceLists.FirstOrDefaultAsync(x => x.Id == priceListId, ct);
            if (list is null) return Results.NotFound();
            db.PriceLists.Remove(list);
            await db.SaveChangesAsync(ct);
            return Results.NoContent();
        }).WithSummary("Xóa bảng giá sau khi người dùng xác nhận");

        group.MapGet("/{priceListId:guid}/items", async (Guid priceListId, string? search, string? category,
            ApplicationDbContext db, CancellationToken ct) =>
        {
            if (!await db.PriceLists.AnyAsync(x => x.Id == priceListId, ct)) return Results.NotFound();
            var rows = db.Products.AsNoTracking().Select(product => new
            {
                product.Id,
                product.Sku,
                product.Name,
                product.CategoryPath,
                product.CostPrice,
                product.SalePrice,
                Price = db.PriceListItems.Where(item => item.PriceListId == priceListId && item.ProductId == product.Id)
                    .Select(item => (decimal?)item.Price).FirstOrDefault(),
                Included = db.PriceListItems.Any(item => item.PriceListId == priceListId && item.ProductId == product.Id),
            });
            if (!string.IsNullOrWhiteSpace(search)) rows = rows.Where(x => x.Sku.Contains(search) || x.Name.Contains(search));
            if (!string.IsNullOrWhiteSpace(category)) rows = rows.Where(x => x.CategoryPath != null && x.CategoryPath.StartsWith(category));
            return Results.Ok(await rows.OrderBy(x => x.Name).Take(500).ToListAsync(ct));
        }).WithSummary("Chi tiết giá theo sản phẩm, gồm cả giá cơ sở để so sánh");

        group.MapPost("/{priceListId:guid}/products/all", async (Guid priceListId, ApplicationDbContext db, CancellationToken ct) =>
        {
            var list = await db.PriceLists.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == priceListId, ct);
            if (list is null) return Results.NotFound();
            var products = await db.Products.AsNoTracking().ToListAsync(ct);
            var sourcePrices = await GetSourcePrices(db, list.SourceType, list.SourcePriceListId, products, ct);
            var existing = list.Items.ToDictionary(x => x.ProductId);
            var count = 0;
            foreach (var product in products)
            {
                if (!sourcePrices.TryGetValue(product.Id, out var source)) continue;
                if (existing.TryGetValue(product.Id, out var item)) item.Price = Calculate(source, list);
                else list.Items.Add(new PriceListItem
                {
                    TenantId = product.TenantId,
                    ProductId = product.Id,
                    Price = Calculate(source, list)
                });
                count++;
            }
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { updated = count });
        }).WithSummary("Thêm/cập nhật toàn bộ sản phẩm theo công thức bảng giá");

        group.MapPut("/{priceListId:guid}/items/{productId:guid}", async (Guid priceListId, Guid productId,
            UpdatePriceRequest request, ApplicationDbContext db, CancellationToken ct) =>
        {
            if (request.Price is < 0 or > 9999999999999999.99m)
                return Results.BadRequest(new { message = "Giá phải nằm trong giới hạn hỗ trợ." });
            var list = await db.PriceLists.FirstOrDefaultAsync(x => x.Id == priceListId, ct);
            if (list is null) return Results.NotFound();
            if (!await db.Products.AnyAsync(x => x.Id == productId, ct)) return Results.NotFound(new { message = "Không tìm thấy hàng hóa." });
            var item = await db.PriceListItems.FirstOrDefaultAsync(x => x.PriceListId == priceListId && x.ProductId == productId, ct);
            if (item is null) db.PriceListItems.Add(new PriceListItem { PriceListId = list.Id, ProductId = productId, Price = request.Price });
            else item.Price = request.Price;
            await db.SaveChangesAsync(ct);
            return Results.NoContent();
        }).WithSummary("Cập nhật giá riêng cho một sản phẩm trong bảng giá");

        group.MapPost("/{priceListId:guid}/items/import", async (Guid priceListId, ImportPricesRequest request,
            ApplicationDbContext db, CancellationToken ct) =>
        {
            if (request.Items is null || request.Items.Count is 0 or > 2000)
                return Results.BadRequest(new { message = "Tệp phải có từ 1 đến 2.000 dòng giá." });
            if (!await db.PriceLists.AnyAsync(x => x.Id == priceListId, ct)) return Results.NotFound();
            if (request.Items.Any(x => string.IsNullOrWhiteSpace(x.Sku) || x.Price < 0))
                return Results.BadRequest(new { message = "Mã hàng bắt buộc và giá phải là số không âm." });
            var skus = request.Items.Select(x => x.Sku.Trim()).Distinct().ToArray();
            var products = await db.Products.Where(x => skus.Contains(x.Sku)).ToDictionaryAsync(x => x.Sku, ct);
            var missing = skus.Where(sku => !products.ContainsKey(sku)).ToArray();
            if (missing.Length > 0)
                return Results.BadRequest(new { message = $"Không tìm thấy mã hàng: {string.Join(", ", missing.Take(10))}" });
            var productIds = products.Values.Select(x => x.Id).ToArray();
            var existing = await db.PriceListItems.Where(x => x.PriceListId == priceListId && productIds.Contains(x.ProductId))
                .ToDictionaryAsync(x => x.ProductId, ct);
            foreach (var row in request.Items)
            {
                var product = products[row.Sku.Trim()];
                if (existing.TryGetValue(product.Id, out var item)) item.Price = row.Price;
                else db.PriceListItems.Add(new PriceListItem { PriceListId = priceListId, ProductId = product.Id, Price = row.Price });
            }
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { updated = request.Items.Count });
        }).WithSummary("Nhập cập nhật giá theo danh sách mã hàng và giá CSV");

        group.MapPost("/{priceListId:guid}/formula", async (Guid priceListId, FormulaRequest request,
            ApplicationDbContext db, CancellationToken ct) =>
        {
            if (request.AdjustmentValue < 0 || request.AdjustmentValue > 9999999999999999.99m
                || request.IsPercentage && request.AdjustmentValue > 100
                || request.RoundingUnit is not (1 or 10 or 100 or 1000 or 10000)
                || request.AdjustmentType is not ("Add" or "Subtract")
                || request.SourceType is not ("SalePrice" or "CostPrice" or "PriceList"))
                return Results.BadRequest(new { message = "Giá trị công thức hoặc mức làm tròn không hợp lệ." });
            var list = await db.PriceLists.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == priceListId, ct);
            if (list is null) return Results.NotFound();
            if (request.SourceType == "PriceList" && (request.SourcePriceListId is null
                || request.SourcePriceListId == list.Id
                || !await db.PriceLists.AnyAsync(x => x.Id == request.SourcePriceListId, ct)))
                return Results.BadRequest(new { message = "Bảng giá nguồn không hợp lệ." });
            list.SourceType = request.SourceType;
            list.SourcePriceListId = request.SourcePriceListId;
            list.AdjustmentType = request.AdjustmentType;
            list.AdjustmentValue = request.AdjustmentValue;
            list.IsPercentage = request.IsPercentage;
            list.RoundingUnit = request.RoundingUnit;
            var products = await db.Products.AsNoTracking().ToListAsync(ct);
            var sourcePrices = await GetSourcePrices(db, list.SourceType, list.SourcePriceListId, products, ct);
            var itemByProduct = list.Items.ToDictionary(x => x.ProductId);
            var updated = 0;
            foreach (var product in products.Where(x => itemByProduct.ContainsKey(x.Id)))
                if (sourcePrices.TryGetValue(product.Id, out var source))
                {
                    itemByProduct[product.Id].Price = Calculate(source, list);
                    updated++;
                }
            await db.SaveChangesAsync(ct);
            return Results.Ok(new { updated });
        }).WithSummary("Xem trước và áp dụng lại công thức cho sản phẩm trong bảng giá");

        var posGroup = app.MapGroup("/api/v1/pos/price-lists").WithTags("POS price lists")
            .RequireAuthorization(AuthorizationPolicies.Authenticated);
        posGroup.MapGet("", async (Guid? customerId, ApplicationDbContext db, HttpContext http, CancellationToken ct) =>
        {
            string? customerGroup = null;
            if (customerId is { } id)
            {
                var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
                if (customer is null) return Results.BadRequest(new { message = "Không tìm thấy khách hàng." });
                customerGroup = customer.GroupName;
            }
            var userId = Guid.TryParse(http.User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed) ? parsed : Guid.Empty;
            var now = DateTimeOffset.UtcNow;
            var candidates = await db.PriceLists.AsNoTracking()
                .Where(x => x.IsActive && x.StartsAt <= now && (x.EndsAt == null || x.EndsAt >= now)).ToListAsync(ct);
            var available = candidates.Where(x => IsInScope(x, customerGroup, userId))
                .Select(x => new { x.Id, x.Name, x.AllowMissingProducts, x.WarnOnMissingProducts, x.EndsAt });
            return Results.Ok(available);
        }).WithSummary("Bảng giá đang hiệu lực và áp dụng được cho hóa đơn hiện tại");

        posGroup.MapGet("/{priceListId:guid}/prices", async (Guid priceListId, Guid? customerId,
            ApplicationDbContext db, HttpContext http, CancellationToken ct) =>
        {
            var list = await db.PriceLists.AsNoTracking().FirstOrDefaultAsync(x => x.Id == priceListId, ct);
            if (list is null) return Results.NotFound();
            var now = DateTimeOffset.UtcNow;
            if (!list.IsActive || list.StartsAt > now || list.EndsAt is { } endsAt && endsAt < now)
                return Results.BadRequest(new { message = "Bảng giá không còn hiệu lực." });
            string? customerGroup = null;
            if (customerId is { } id)
            {
                var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
                if (customer is null) return Results.BadRequest(new { message = "Không tìm thấy khách hàng." });
                customerGroup = customer.GroupName;
            }
            var userId = Guid.TryParse(http.User.FindFirstValue(ClaimTypes.NameIdentifier), out var parsed) ? parsed : Guid.Empty;
            if (!IsInScope(list, customerGroup, userId)) return Results.NotFound();
            var prices = await db.PriceListItems.AsNoTracking().Where(x => x.PriceListId == list.Id)
                .Select(x => new { x.ProductId, x.Price }).ToListAsync(ct);
            return Results.Ok(new { list.Id, list.Name, list.AllowMissingProducts, list.WarnOnMissingProducts, prices });
        }).WithSummary("Giá theo sản phẩm cho bảng giá đang áp dụng trên POS");

        return app;
    }

    private static bool IsInScope(PriceList list, string? customerGroup, Guid userId)
    {
        var branches = JsonSerializer.Deserialize<Guid[]>(list.BranchIdsJson, JsonOptions) ?? [];
        if (branches.Length > 0) return false; // Tryum hiện chưa có ngữ cảnh chi nhánh trên POS.
        var groups = JsonSerializer.Deserialize<string[]>(list.CustomerGroupsJson, JsonOptions) ?? [];
        if (groups.Length > 0 && (customerGroup is null || !groups.Contains(customerGroup, StringComparer.OrdinalIgnoreCase))) return false;
        var creators = JsonSerializer.Deserialize<Guid[]>(list.CreatorIdsJson, JsonOptions) ?? [];
        return creators.Length == 0 || creators.Contains(userId);
    }

    private static string? Validate(PriceListRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 160) return "Tên bảng giá là bắt buộc (tối đa 160 ký tự).";
        if (request.EndsAt is { } ends && ends <= request.StartsAt) return "Thời điểm kết thúc phải sau thời điểm bắt đầu.";
        if (request.AdjustmentValue < 0 || request.AdjustmentValue > 9999999999999999.99m
            || request.IsPercentage && request.AdjustmentValue > 100) return "Giá trị công thức không hợp lệ.";
        if (request.AdjustmentType is not ("Add" or "Subtract")) return "Phép tính chỉ có thể là cộng hoặc trừ.";
        if (request.SourceType is not ("SalePrice" or "CostPrice" or "PriceList")) return "Loại giá nguồn không hợp lệ.";
        if (request.RoundingUnit is not (1 or 10 or 100 or 1000 or 10000)) return "Mức làm tròn không hợp lệ.";
        return null;
    }

    private static void Apply(PriceList list, PriceListRequest request, string name)
    {
        list.Name = name; list.StartsAt = request.StartsAt; list.EndsAt = request.EndsAt; list.IsActive = request.IsActive;
        list.SourceType = request.SourceType; list.SourcePriceListId = request.SourcePriceListId;
        list.AdjustmentType = request.AdjustmentType; list.AdjustmentValue = request.AdjustmentValue;
        list.IsPercentage = request.IsPercentage; list.RoundingUnit = request.RoundingUnit;
        list.AutoUpdateFromSource = request.AutoUpdateFromSource; list.IncludeSourceProducts = request.IncludeSourceProducts;
        list.AllowMissingProducts = request.AllowMissingProducts; list.WarnOnMissingProducts = request.WarnOnMissingProducts;
        list.BranchIdsJson = JsonSerializer.Serialize(request.BranchIds ?? [], JsonOptions);
        list.CustomerGroupsJson = JsonSerializer.Serialize(request.CustomerGroups ?? [], JsonOptions);
        list.CreatorIdsJson = JsonSerializer.Serialize(request.CreatorIds ?? [], JsonOptions);
    }

    private static async Task<Dictionary<Guid, decimal>> GetSourcePrices(ApplicationDbContext db, string sourceType,
        Guid? sourceListId, IReadOnlyCollection<Product> products, CancellationToken ct)
    {
        if (sourceType == "PriceList" && sourceListId is { } listId)
            return await db.PriceListItems.AsNoTracking().Where(x => x.PriceListId == listId)
                .ToDictionaryAsync(x => x.ProductId, x => x.Price, ct);
        return products.Where(x => (sourceType == "CostPrice" ? x.CostPrice : x.SalePrice) is not null)
            .ToDictionary(x => x.Id, x => sourceType == "CostPrice" ? x.CostPrice!.Value : x.SalePrice!.Value);
    }

    private static decimal Calculate(decimal source, PriceList list)
    {
        var delta = list.IsPercentage ? source * list.AdjustmentValue / 100m : list.AdjustmentValue;
        var value = list.AdjustmentType == "Subtract" ? Math.Max(0, source - delta) : source + delta;
        return Math.Round(value / list.RoundingUnit, MidpointRounding.AwayFromZero) * list.RoundingUnit;
    }

    public sealed record PriceListRequest(string Name, DateTimeOffset StartsAt, DateTimeOffset? EndsAt,
        bool IsActive, string SourceType, Guid? SourcePriceListId, string AdjustmentType, decimal AdjustmentValue,
        bool IsPercentage, int RoundingUnit, bool AutoUpdateFromSource, bool IncludeSourceProducts,
        bool AllowMissingProducts, bool WarnOnMissingProducts, Guid[]? BranchIds, string[]? CustomerGroups, Guid[]? CreatorIds);
    public sealed record UpdatePriceRequest(decimal Price);
    public sealed record ImportPricesRequest(IReadOnlyList<ImportedPrice> Items);
    public sealed record ImportedPrice(string Sku, decimal Price);
    public sealed record FormulaRequest(string SourceType, Guid? SourcePriceListId, string AdjustmentType,
        decimal AdjustmentValue, bool IsPercentage, int RoundingUnit);
}
