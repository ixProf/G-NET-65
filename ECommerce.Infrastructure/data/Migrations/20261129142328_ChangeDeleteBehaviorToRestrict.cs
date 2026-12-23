using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Infrastructure.data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeDeleteBehaviorToRestrict : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_products_product_brands_brand_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_products_product_types_type_id",
                table: "products");

            migrationBuilder.AddForeignKey(
                name: "fk_products_product_brands_brand_id",
                table: "products",
                column: "brand_id",
                principalTable: "product_brands",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_products_product_types_type_id",
                table: "products",
                column: "type_id",
                principalTable: "product_types",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_products_product_brands_brand_id",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "fk_products_product_types_type_id",
                table: "products");

            migrationBuilder.AddForeignKey(
                name: "fk_products_product_brands_brand_id",
                table: "products",
                column: "brand_id",
                principalTable: "product_brands",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_products_product_types_type_id",
                table: "products",
                column: "type_id",
                principalTable: "product_types",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
