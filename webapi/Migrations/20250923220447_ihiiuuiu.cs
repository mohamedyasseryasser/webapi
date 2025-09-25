using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class ihiiuuiu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "orderid",
                table: "SuppliersInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SuppliersInvoices_orderid",
                table: "SuppliersInvoices",
                column: "orderid");

            migrationBuilder.AddForeignKey(
                name: "FK_SuppliersInvoices_PurchasingOrder_orderid",
                table: "SuppliersInvoices",
                column: "orderid",
                principalTable: "PurchasingOrder",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SuppliersInvoices_PurchasingOrder_orderid",
                table: "SuppliersInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SuppliersInvoices_orderid",
                table: "SuppliersInvoices");

            migrationBuilder.DropColumn(
                name: "orderid",
                table: "SuppliersInvoices");
        }
    }
}
