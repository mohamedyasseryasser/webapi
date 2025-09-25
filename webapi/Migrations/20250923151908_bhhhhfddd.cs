using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class bhhhhfddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_transections_Suppliers_SupplierId",
                table: "transections");

            migrationBuilder.DropTable(
                name: "costs");

            migrationBuilder.DropIndex(
                name: "IX_transections_SupplierId",
                table: "transections");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                table: "transections");

            migrationBuilder.DropColumn(
                name: "TotalReceivables",
                table: "Suppliers");

            migrationBuilder.CreateTable(
                name: "PurchasingOrder",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    totalamount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    suppliername = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    supplier_id = table.Column<int>(type: "int", nullable: false),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchasingOrder", x => x.id);
                    table.ForeignKey(
                        name: "FK_PurchasingOrder_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SuppliersInvoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierId = table.Column<int>(type: "int", nullable: false),
                    suppliername = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuppliersInvoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuppliersInvoices_Suppliers_SupplierId",
                        column: x => x.SupplierId,
                        principalTable: "Suppliers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "purchasingorderitems",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_id = table.Column<int>(type: "int", nullable: true),
                    product_name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    priceforcustomer = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    originalprice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    order_id = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_purchasingorderitems", x => x.id);
                    table.ForeignKey(
                        name: "FK_purchasingorderitems_PurchasingOrder_order_id",
                        column: x => x.order_id,
                        principalTable: "PurchasingOrder",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_purchasingorderitems_products_product_id",
                        column: x => x.product_id,
                        principalTable: "products",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "SuppliersPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SupplierInvoiceId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SuppliersPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SuppliersPayments_SuppliersInvoices_SupplierInvoiceId",
                        column: x => x.SupplierInvoiceId,
                        principalTable: "SuppliersInvoices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PurchasingOrder_SupplierId",
                table: "PurchasingOrder",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_purchasingorderitems_order_id",
                table: "purchasingorderitems",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_purchasingorderitems_product_id",
                table: "purchasingorderitems",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_SuppliersInvoices_SupplierId",
                table: "SuppliersInvoices",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_SuppliersPayments_SupplierInvoiceId",
                table: "SuppliersPayments",
                column: "SupplierInvoiceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "purchasingorderitems");

            migrationBuilder.DropTable(
                name: "SuppliersPayments");

            migrationBuilder.DropTable(
                name: "PurchasingOrder");

            migrationBuilder.DropTable(
                name: "SuppliersInvoices");

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                table: "transections",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalReceivables",
                table: "Suppliers",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "costs",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    employee_id = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    costdescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    costname = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    costprice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_costs", x => x.id);
                    table.ForeignKey(
                        name: "FK_costs_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_transections_SupplierId",
                table: "transections",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_costs_employee_id",
                table: "costs",
                column: "employee_id");

            migrationBuilder.AddForeignKey(
                name: "FK_transections_Suppliers_SupplierId",
                table: "transections",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");
        }
    }
}
