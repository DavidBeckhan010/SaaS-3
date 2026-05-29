using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SaaS3.Purchasing.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryCategoryNav : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_InventoryItems_CategoryId",
                table: "InventoryItems",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_InventoryItems_PurchaseCategories_CategoryId",
                table: "InventoryItems",
                column: "CategoryId",
                principalTable: "PurchaseCategories",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InventoryItems_PurchaseCategories_CategoryId",
                table: "InventoryItems");

            migrationBuilder.DropIndex(
                name: "IX_InventoryItems_CategoryId",
                table: "InventoryItems");
        }
    }
}
