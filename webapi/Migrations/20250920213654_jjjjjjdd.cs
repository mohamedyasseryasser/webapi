using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class jjjjjjdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_Suppliers_SupplierId",
                table: "products");

            migrationBuilder.DropColumn(
                name: "TotalCollection",
                table: "Suppliers");

            migrationBuilder.RenameColumn(
                name: "supplier",
                table: "products",
                newName: "suppliername");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "products",
                newName: "suplier_id");

            migrationBuilder.RenameIndex(
                name: "IX_products_SupplierId",
                table: "products",
                newName: "IX_products_suplier_id");

            migrationBuilder.AddForeignKey(
                name: "FK_products_Suppliers_suplier_id",
                table: "products",
                column: "suplier_id",
                principalTable: "Suppliers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_Suppliers_suplier_id",
                table: "products");

            migrationBuilder.RenameColumn(
                name: "suppliername",
                table: "products",
                newName: "supplier");

            migrationBuilder.RenameColumn(
                name: "suplier_id",
                table: "products",
                newName: "SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_products_suplier_id",
                table: "products",
                newName: "IX_products_SupplierId");

            migrationBuilder.AddColumn<decimal>(
                name: "TotalCollection",
                table: "Suppliers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddForeignKey(
                name: "FK_products_Suppliers_SupplierId",
                table: "products",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");
        }
    }
}
