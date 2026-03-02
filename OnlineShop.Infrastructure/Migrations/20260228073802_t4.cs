using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class t4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrderNumber",
                table: "Order",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 28, 7, 38, 0, 941, DateTimeKind.Utc).AddTicks(1959));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 28, 7, 38, 0, 941, DateTimeKind.Utc).AddTicks(1961));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 28, 7, 38, 0, 941, DateTimeKind.Utc).AddTicks(1962));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 28, 7, 38, 0, 941, DateTimeKind.Utc).AddTicks(1963));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OrderNumber",
                table: "Order");

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 4, 39, 11, 288, DateTimeKind.Utc).AddTicks(6612));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 4, 39, 11, 288, DateTimeKind.Utc).AddTicks(6616));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 4, 39, 11, 288, DateTimeKind.Utc).AddTicks(6616));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 23, 4, 39, 11, 288, DateTimeKind.Utc).AddTicks(6617));
        }
    }
}
