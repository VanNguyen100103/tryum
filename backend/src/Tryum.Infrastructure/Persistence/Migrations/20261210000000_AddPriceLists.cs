using System;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Tryum.Infrastructure.Persistence;

#nullable disable

namespace Tryum.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261210000000_AddPriceLists")]
public partial class AddPriceLists : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(name: "PriceListId", table: "orders", type: "uuid", nullable: true);

        migrationBuilder.CreateTable(
            name: "price_lists",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EndsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                SourceType = table.Column<string>(type: "character varying(24)", maxLength: 24, nullable: false),
                SourcePriceListId = table.Column<Guid>(type: "uuid", nullable: true),
                AdjustmentType = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                AdjustmentValue = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                IsPercentage = table.Column<bool>(type: "boolean", nullable: false),
                RoundingUnit = table.Column<int>(type: "integer", nullable: false),
                AutoUpdateFromSource = table.Column<bool>(type: "boolean", nullable: false),
                IncludeSourceProducts = table.Column<bool>(type: "boolean", nullable: false),
                AllowMissingProducts = table.Column<bool>(type: "boolean", nullable: false),
                WarnOnMissingProducts = table.Column<bool>(type: "boolean", nullable: false),
                BranchIdsJson = table.Column<string>(type: "jsonb", nullable: false),
                CustomerGroupsJson = table.Column<string>(type: "jsonb", nullable: false),
                CreatorIdsJson = table.Column<string>(type: "jsonb", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_price_lists", x => x.Id));

        migrationBuilder.CreateTable(
            name: "price_list_items",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                PriceListId = table.Column<Guid>(type: "uuid", nullable: false),
                ProductId = table.Column<Guid>(type: "uuid", nullable: false),
                Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_price_list_items", x => x.Id);
                table.ForeignKey("FK_price_list_items_price_lists_PriceListId", x => x.PriceListId,
                    "price_lists", "Id", onDelete: ReferentialAction.Cascade);
                table.ForeignKey("FK_price_list_items_products_ProductId", x => x.ProductId,
                    "products", "Id", onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(name: "ix_price_lists_tenant_name", table: "price_lists",
            columns: new[] { "TenantId", "Name" }, unique: true);
        migrationBuilder.CreateIndex(name: "ix_price_list_items_tenant_list_product", table: "price_list_items",
            columns: new[] { "TenantId", "PriceListId", "ProductId" }, unique: true);
        migrationBuilder.CreateIndex(name: "IX_price_list_items_PriceListId", table: "price_list_items", column: "PriceListId");
        migrationBuilder.CreateIndex(name: "IX_price_list_items_ProductId", table: "price_list_items", column: "ProductId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "price_list_items");
        migrationBuilder.DropTable(name: "price_lists");
        migrationBuilder.DropColumn(name: "PriceListId", table: "orders");
    }
}
