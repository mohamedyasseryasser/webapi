using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class iiudldff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_suppliers_supplierid",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "FK_transections_suppliers_supplierid",
                table: "transections");

            migrationBuilder.DropPrimaryKey(
                name: "PK_suppliers",
                table: "suppliers");

            migrationBuilder.RenameTable(
                name: "suppliers",
                newName: "Suppliers");

            migrationBuilder.RenameColumn(
                name: "supplierid",
                table: "transections",
                newName: "SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_transections_supplierid",
                table: "transections",
                newName: "IX_transections_SupplierId");

            migrationBuilder.RenameColumn(
                name: "phone",
                table: "Suppliers",
                newName: "Phone");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Suppliers",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Totalreceivables",
                table: "Suppliers",
                newName: "TotalReceivables");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Suppliers",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "supplierid",
                table: "products",
                newName: "SupplierId");

            migrationBuilder.RenameIndex(
                name: "IX_products_supplierid",
                table: "products",
                newName: "IX_products_SupplierId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Suppliers",
                table: "Suppliers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_products_Suppliers_SupplierId",
                table: "products",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_transections_Suppliers_SupplierId",
                table: "transections",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_Suppliers_SupplierId",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "FK_transections_Suppliers_SupplierId",
                table: "transections");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Suppliers",
                table: "Suppliers");

            migrationBuilder.RenameTable(
                name: "Suppliers",
                newName: "suppliers");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "transections",
                newName: "supplierid");

            migrationBuilder.RenameIndex(
                name: "IX_transections_SupplierId",
                table: "transections",
                newName: "IX_transections_supplierid");

            migrationBuilder.RenameColumn(
                name: "TotalReceivables",
                table: "suppliers",
                newName: "Totalreceivables");

            migrationBuilder.RenameColumn(
                name: "Phone",
                table: "suppliers",
                newName: "phone");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "suppliers",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "suppliers",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "SupplierId",
                table: "products",
                newName: "supplierid");

            migrationBuilder.RenameIndex(
                name: "IX_products_SupplierId",
                table: "products",
                newName: "IX_products_supplierid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_suppliers",
                table: "suppliers",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_products_suppliers_supplierid",
                table: "products",
                column: "supplierid",
                principalTable: "suppliers",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_transections_suppliers_supplierid",
                table: "transections",
                column: "supplierid",
                principalTable: "suppliers",
                principalColumn: "id");
        }
    }
}
