using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class t7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Role_User_UserID",
                table: "Role");

            migrationBuilder.DropIndex(
                name: "IX_Role_UserID",
                table: "Role");

            migrationBuilder.DropIndex(
                name: "IX_Cart_UserID",
                table: "Cart");

            migrationBuilder.DropColumn(
                name: "UserID",
                table: "Role");

            migrationBuilder.CreateTable(
                name: "UserRoles",
                columns: table => new
                {
                    RolesRoleID = table.Column<int>(type: "int", nullable: false),
                    UsersUserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserRoles", x => new { x.RolesRoleID, x.UsersUserID });
                    table.ForeignKey(
                        name: "FK_UserRoles_Role_RolesRoleID",
                        column: x => x.RolesRoleID,
                        principalTable: "Role",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UserRoles_User_UsersUserID",
                        column: x => x.UsersUserID,
                        principalTable: "User",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_Cart_UserID",
                table: "Cart",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UserRoles_UsersUserID",
                table: "UserRoles",
                column: "UsersUserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserRoles");

            migrationBuilder.DropIndex(
                name: "IX_Cart_UserID",
                table: "Cart");

            migrationBuilder.AddColumn<int>(
                name: "UserID",
                table: "Role",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 1,
                columns: new[] { "CreatedAt", "UserID" },
                values: new object[] { new DateTime(2026, 2, 28, 7, 47, 29, 496, DateTimeKind.Utc).AddTicks(2868), null });

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 2,
                columns: new[] { "CreatedAt", "UserID" },
                values: new object[] { new DateTime(2026, 2, 28, 7, 47, 29, 496, DateTimeKind.Utc).AddTicks(2871), null });

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 3,
                columns: new[] { "CreatedAt", "UserID" },
                values: new object[] { new DateTime(2026, 2, 28, 7, 47, 29, 496, DateTimeKind.Utc).AddTicks(2872), null });

            migrationBuilder.UpdateData(
                table: "Role",
                keyColumn: "RoleID",
                keyValue: 4,
                columns: new[] { "CreatedAt", "UserID" },
                values: new object[] { new DateTime(2026, 2, 28, 7, 47, 29, 496, DateTimeKind.Utc).AddTicks(2873), null });

            migrationBuilder.CreateIndex(
                name: "IX_Role_UserID",
                table: "Role",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_Cart_UserID",
                table: "Cart",
                column: "UserID");

            migrationBuilder.AddForeignKey(
                name: "FK_Role_User_UserID",
                table: "Role",
                column: "UserID",
                principalTable: "User",
                principalColumn: "UserID");
        }
    }
}
