using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class oioiuouou : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "supplierid",
                table: "transections",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "supplierid",
                table: "products",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "suppliers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Totalreceivables = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalCollection = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_suppliers", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_transections_supplierid",
                table: "transections",
                column: "supplierid");

            migrationBuilder.CreateIndex(
                name: "IX_products_supplierid",
                table: "products",
                column: "supplierid");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_products_suppliers_supplierid",
                table: "products");

            migrationBuilder.DropForeignKey(
                name: "FK_transections_suppliers_supplierid",
                table: "transections");

            migrationBuilder.DropTable(
                name: "suppliers");

            migrationBuilder.DropIndex(
                name: "IX_transections_supplierid",
                table: "transections");

            migrationBuilder.DropIndex(
                name: "IX_products_supplierid",
                table: "products");

            migrationBuilder.DropColumn(
                name: "supplierid",
                table: "transections");

            migrationBuilder.DropColumn(
                name: "supplierid",
                table: "products");
        }
    }
}
