using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.MVC.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class Update_User : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Users");

            migrationBuilder.CreateTable(
                name: "LocalIdentityUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", nullable: true),
                    Email = table.Column<string>(type: "TEXT", nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalIdentityUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocalIdentityUsers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(6848), "Reba", "Krajcik" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7421), "Shaniya", "Schimmel" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7471), "Sally", "O'Conner" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7501), "Mabelle", "Farrell" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7530), "Lorine", "Little" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7557), "Adam", "Feeney" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7581), "Darby", "Roberts" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7607), "Shana", "Crooks" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7633), "Obie", "Parker" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 796, DateTimeKind.Local).AddTicks(7658), "Maia", "Jast" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5104) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5147) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5151) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5173) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5177) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5187) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5204) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5208) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5211) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5229) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5232) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5255) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5274) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5278) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5293) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5364) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5387) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5406) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5410) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5413) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5429) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5444) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5460) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5463) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5479) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5482) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5497) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5501) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5517) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5521) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5524) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5542) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5558) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5561) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5564) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5579) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5583) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5586) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5615) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5619) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5623) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5641) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5657) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5660) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5663) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5680) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5684) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5687) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5703) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5706) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5709) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5725) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5741) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5745) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5749) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5764) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5768) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5783) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5787) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5790) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5806) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5810) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5813) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5831) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5835) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(5850) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 806, DateTimeKind.Local).AddTicks(6161));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(3066));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(3918));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(6029));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(6654));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(7023));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(7489));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(8113));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(8612));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(9215));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 807, DateTimeKind.Local).AddTicks(9663));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(727));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(1198));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(1739));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(2366));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(3030));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(3717));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(4344));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(4907));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(5516));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(6047));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(6758));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(7350));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(7840));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(8583));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(9178));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 808, DateTimeKind.Local).AddTicks(9683));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(442));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(1067));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 809, DateTimeKind.Local).AddTicks(1696));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 792, DateTimeKind.Local).AddTicks(1729), "Electronic" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 792, DateTimeKind.Local).AddTicks(5724), "Folk" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 792, DateTimeKind.Local).AddTicks(5866), "Pop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 792, DateTimeKind.Local).AddTicks(5896), "Hip Hop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 792, DateTimeKind.Local).AddTicks(5925), "Folk" });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 818, DateTimeKind.Local).AddTicks(8305));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4594));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4744));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4783));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4811));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4841));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4870));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4899));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4930));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4959));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(4986));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5015));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5045));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5074));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5102));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5131));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5160));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5188));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5217));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 819, DateTimeKind.Local).AddTicks(5247));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 813, DateTimeKind.Local).AddTicks(1948));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(2789));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(3051));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(3116));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(3160));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(3202));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(3243));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(3286));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(3326));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 814, DateTimeKind.Local).AddTicks(3366));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 799, DateTimeKind.Local).AddTicks(7248), "Kuhic - Schinner" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 800, DateTimeKind.Local).AddTicks(1368), "Klein Group" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 800, DateTimeKind.Local).AddTicks(4435), "Willms Inc" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 800, DateTimeKind.Local).AddTicks(5151), "Osinski, Torphy and Lubowitz" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 800, DateTimeKind.Local).AddTicks(5728), "Gaylord, Welch and Farrell" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(1144));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(4864));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(5167));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(5297));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(5406));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(5508));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(5607));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(5729));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(5834));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(5932));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6042));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6150));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6264));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6369));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6473));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6597));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6705));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6806));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(6909));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 824, DateTimeKind.Local).AddTicks(7008));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 786, DateTimeKind.Local).AddTicks(6983), "Olin.Grimes58@gmail.com" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(5287), "Cecil49@gmail.com", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(5891), "Nichole_Yundt78@hotmail.com", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(6129), "Edgardo53@gmail.com", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(6302), "Verla.Nienow@gmail.com" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(6490), "Kara71@hotmail.com" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(6664), "Freddy_Davis52@yahoo.com", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(6830), "Charles_Stark@gmail.com" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(6982), "Elnora52@hotmail.com" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 787, DateTimeKind.Local).AddTicks(7088), "Nannie_Price@hotmail.com", 0 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8743), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8777), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8783), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8789) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8794), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8800), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8805), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8811), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8817), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8822), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8828) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8833), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8838), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8845), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8851), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8856), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8862), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8867) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8892), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8899), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8904), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8910), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8915), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8920), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8926), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8932), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8937), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8943), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8948), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(8954), 7 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 828, DateTimeKind.Local).AddTicks(9639));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(4762));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(4926));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(4971));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(5007));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(5040));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(5073));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(5145));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(5176));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 20, 51, 829, DateTimeKind.Local).AddTicks(5209));

            migrationBuilder.CreateIndex(
                name: "IX_LocalIdentityUsers_UserId",
                table: "LocalIdentityUsers",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocalIdentityUsers");

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7460), "Dessie", "Zemlak" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7868), "Terrill", "Robel" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7912), "Audra", "Schuppe" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7940), "Dillon", "Frami" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7967), "Marley", "Schamberger" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7993), "Retha", "Blick" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(8020), "Jordy", "King" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(8045), "Micah", "Schowalter" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(8166), "Alanna", "Blick" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(8201), "Clarabelle", "Kuphal" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(3039) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(3184) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4580) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4777) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4786) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4805) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4842) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4849) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4855) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4891) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4899) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4928) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4962) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4969) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4999) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5007) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5013) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5046) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5053) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5085) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5092) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5098) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5126) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5156) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5186) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5193) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5221) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5228) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5431) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5472) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5479) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5485) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5518) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5547) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5554) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5561) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5592) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5599) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5605) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5635) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5642) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5649) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5677) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5706) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5713) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5719) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5748) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5755) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5761) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5790) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5797) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5803) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5831) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5860) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5867) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5873) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5974) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5982) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6011) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6019) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6026) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6056) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6063) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6069) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6102) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6109) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6139) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 352, DateTimeKind.Local).AddTicks(5868));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 352, DateTimeKind.Local).AddTicks(9561));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(128));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(609));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(994));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(1319));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(1684));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(2129));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(2516));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(3069));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(3434));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(3855));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(4101));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(4437));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(4783));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(5087));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(5516));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(5919));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(6275));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(6637));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(6911));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(7343));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(7708));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(8036));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(8485));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(8866));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(9145));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(9581));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(9950));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(327));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(1958), "Reggae" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(4421), "Hip Hop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(4526), "Rap" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(4547), "Reggae" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(4564), "Rock" });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(193));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(2909));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3016));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3047));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3068));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3089));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3109));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3130));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3151));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3237));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3261));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3281));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3322));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3344));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3364));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3384));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3404));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3424));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3445));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3465));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 360, DateTimeKind.Local).AddTicks(1269));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(151));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(315));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(349));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(375));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(401));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(426));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(451));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(475));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(500));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 348, DateTimeKind.Local).AddTicks(216), "Schaden - Howell" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 348, DateTimeKind.Local).AddTicks(3435), "Hermann - Nicolas" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 348, DateTimeKind.Local).AddTicks(4215), "Turcotte, Pollich and Satterfield" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 348, DateTimeKind.Local).AddTicks(4596), "Kuvalis LLC" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 349, DateTimeKind.Local).AddTicks(610), "Moore - Beatty" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(6540));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(8788));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9016));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9097));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9162));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9220));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9281));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9345));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9405));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9460));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9519));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9589));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9646));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9703));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9760));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9818));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9880));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9938));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9994));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 382, DateTimeKind.Local).AddTicks(60));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 336, DateTimeKind.Local).AddTicks(9477), "Margie.Brakus@gmail.com", "Kasandra", "Yundt", "HashedPassword" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(3867), "Natasha.Prohaska@yahoo.com", "Jairo", "Hintz", "HashedPassword", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4278), "Libby83@yahoo.com", "Gabriel", "Doyle", "HashedPassword", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4425), "Kristian42@gmail.com", "Annabell", "Tillman", "HashedPassword", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4666), "Trevor55@gmail.com", "Tevin", "Boyer", "HashedPassword" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4796), "Cornelius43@gmail.com", "Cora", "Koelpin", "HashedPassword" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4922), "Constance_Brown65@hotmail.com", "Alvina", "Senger", "HashedPassword", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(5055), "Newton42@gmail.com", "Jerad", "Okuneva", "HashedPassword" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(5208), "Madisen.Okuneva25@gmail.com", "Frederik", "Parker", "HashedPassword" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(5332), "Frederick.Oberbrunner@yahoo.com", "Kamille", "Glover", "HashedPassword", 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4452), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4489), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4494), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4499) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4503), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4508), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4513), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4518), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4523), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4528), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4532) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4538), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4542), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4547), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4551), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4556), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4560), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4565) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4570), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4574), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4579), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4585), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4589), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4595), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4599), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4625), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4631), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4635), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4640), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4645), 3 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 384, DateTimeKind.Local).AddTicks(6526));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(663));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(845));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(891));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(925));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(960));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(995));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(1027));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(1059));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(1090));
        }
    }
}
