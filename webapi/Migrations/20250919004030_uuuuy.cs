using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class uuuuy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_orderitems_products_product_id",
                table: "orderitems");

            migrationBuilder.AddColumn<decimal>(
                name: "price",
                table: "orderitems",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "product_name",
                table: "orderitems",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_orderitems_products_product_id",
                table: "orderitems",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_orderitems_products_product_id",
                table: "orderitems");

            migrationBuilder.DropColumn(
                name: "price",
                table: "orderitems");

            migrationBuilder.DropColumn(
                name: "product_name",
                table: "orderitems");

            migrationBuilder.AddForeignKey(
                name: "FK_orderitems_products_product_id",
                table: "orderitems",
                column: "product_id",
                principalTable: "products",
                principalColumn: "id");
        }
    }
}
