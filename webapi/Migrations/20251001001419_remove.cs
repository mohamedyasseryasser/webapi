using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace webapi.Migrations
{
    /// <inheritdoc />
    public partial class remove : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employeesPayRollies_employees_employeeid",
                table: "employeesPayRollies");

            migrationBuilder.DropForeignKey(
                name: "FK_salesorders_employees_saler_id",
                table: "salesorders");

            migrationBuilder.AddForeignKey(
                name: "FK_employeesPayRollies_employees_employeeid",
                table: "employeesPayRollies",
                column: "employeeid",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_salesorders_employees_saler_id",
                table: "salesorders",
                column: "saler_id",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_employeesPayRollies_employees_employeeid",
                table: "employeesPayRollies");

            migrationBuilder.DropForeignKey(
                name: "FK_salesorders_employees_saler_id",
                table: "salesorders");

            migrationBuilder.AddForeignKey(
                name: "FK_employeesPayRollies_employees_employeeid",
                table: "employeesPayRollies",
                column: "employeeid",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_salesorders_employees_saler_id",
                table: "salesorders",
                column: "saler_id",
                principalTable: "employees",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
