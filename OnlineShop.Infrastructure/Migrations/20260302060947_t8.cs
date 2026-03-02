using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class t8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 2, 6, 9, 47, 239, DateTimeKind.Utc).AddTicks(5064));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 2, 6, 9, 47, 239, DateTimeKind.Utc).AddTicks(5067));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 2, 6, 9, 47, 239, DateTimeKind.Utc).AddTicks(5068));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 2, 6, 9, 47, 239, DateTimeKind.Utc).AddTicks(5069));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 2, 6, 7, 37, 614, DateTimeKind.Utc).AddTicks(3441));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 2, 6, 7, 37, 614, DateTimeKind.Utc).AddTicks(3445));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 2, 6, 7, 37, 614, DateTimeKind.Utc).AddTicks(3446));

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2026, 3, 2, 6, 7, 37, 614, DateTimeKind.Utc).AddTicks(3447));
        }
    }
}
