using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class fffryruuurrr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchasingOrder_Suppliers_SupplierId",
                table: "PurchasingOrder");

            migrationBuilder.DropIndex(
                name: "IX_PurchasingOrder_SupplierId",
                table: "PurchasingOrder");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "PurchasingOrder");

            migrationBuilder.CreateIndex(
                name: "IX_PurchasingOrder_supplier_id",
                table: "PurchasingOrder",
                column: "supplier_id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchasingOrder_Suppliers_supplier_id",
                table: "PurchasingOrder",
                column: "supplier_id",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchasingOrder_Suppliers_supplier_id",
                table: "PurchasingOrder");

            migrationBuilder.DropIndex(
                name: "IX_PurchasingOrder_supplier_id",
                table: "PurchasingOrder");

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "PurchasingOrder",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_PurchasingOrder_SupplierId",
                table: "PurchasingOrder",
                column: "SupplierId");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchasingOrder_Suppliers_SupplierId",
                table: "PurchasingOrder",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
