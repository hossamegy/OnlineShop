using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OnlineShop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class t2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Role",
                columns: new[] { "RoleID", "CreatedAt", "IsDeleted", "RoleType", "UpdatedAt", "UserID" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 23, 4, 39, 11, 288, DateTimeKind.Utc).AddTicks(6612), false, 0, null, null },
                    { 2, new DateTime(2026, 2, 23, 4, 39, 11, 288, DateTimeKind.Utc).AddTicks(6616), false, 1, null, null },
                    { 3, new DateTime(2026, 2, 23, 4, 39, 11, 288, DateTimeKind.Utc).AddTicks(6616), false, 2, null, null },
                    { 4, new DateTime(2026, 2, 23, 4, 39, 11, 288, DateTimeKind.Utc).AddTicks(6617), false, 3, null, null }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 4);
        }
    }
}
