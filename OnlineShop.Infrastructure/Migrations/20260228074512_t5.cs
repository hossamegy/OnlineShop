using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class t5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 28, 7, 45, 12, 152, DateTimeKind.Utc).AddTicks(4416));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 28, 7, 45, 12, 152, DateTimeKind.Utc).AddTicks(4419));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 28, 7, 45, 12, 152, DateTimeKind.Utc).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 2, 28, 7, 45, 12, 152, DateTimeKind.Utc).AddTicks(4466));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
    }
}
