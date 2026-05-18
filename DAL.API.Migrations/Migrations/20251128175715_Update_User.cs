using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.API.Migrations.Migrations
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

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Users",
                newName: "Username");

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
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
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(5249), "Ceasar", "Keebler" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(5823), "Adolph", "Koelpin" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(5870), "Felicia", "Barrows" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(5899), "Justice", "Thiel" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(5925), "Jayme", "Sawayn" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(5951), "Melody", "Goldner" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(5977), "Alverta", "Pouros" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(6003), "Earnestine", "Jacobi" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(6029), "Malcolm", "Hauck" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 202, DateTimeKind.Local).AddTicks(6053), "Sadie", "Mann" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1684) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1717) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1721) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1745) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1750) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1757) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1775) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1778) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1782) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1799) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1803) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1819) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1835) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1839) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1854) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1858) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1861) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1877) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1881) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1895) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1900) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1903) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1929) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1945) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1960) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1964) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1979) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1983) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(1998) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2002) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2016) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2020) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2023) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2040) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2055) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2059) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2062) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2077) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2080) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2084) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2100) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2103) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2106) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2122) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2139) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2142) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2146) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2228) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2233) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2236) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2255) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2259) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2262) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2278) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2293) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2297) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2300) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2315) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2319) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2333) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2337) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2340) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2355) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2358) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2362) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2379) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2382) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 57, 14, 211, DateTimeKind.Local).AddTicks(2398) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 209, DateTimeKind.Local).AddTicks(5305));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 209, DateTimeKind.Local).AddTicks(9642));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(147));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(585));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(963));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(1180));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(1481));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(1872));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(2104));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(2468));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(2767));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(3137));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(3406));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(3698));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(4027));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(4343));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(4694));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(5029));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(5339));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(5661));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(5955));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(6333));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(6640));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(6926));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(7279));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(7593));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(7867));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(8259));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(8588));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 210, DateTimeKind.Local).AddTicks(8926));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 172, DateTimeKind.Local).AddTicks(8873), "Rock" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 173, DateTimeKind.Local).AddTicks(2058), "Non Music" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 173, DateTimeKind.Local).AddTicks(2197), "Rock" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 173, DateTimeKind.Local).AddTicks(2238), "Country" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 173, DateTimeKind.Local).AddTicks(2270), "Reggae" });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 216, DateTimeKind.Local).AddTicks(9381));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(1729));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(1904));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(1933));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(1953));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(1975));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(1995));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2019));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2041));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2062));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2081));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2103));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2124));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2145));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2165));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2185));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2206));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2225));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2246));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 217, DateTimeKind.Local).AddTicks(2266));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 213, DateTimeKind.Local).AddTicks(7751));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5215));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5366));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5405));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5432));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5459));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5485));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5509));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5536));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 214, DateTimeKind.Local).AddTicks(5560));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 204, DateTimeKind.Local).AddTicks(9902), "Zulauf, Dooley and Homenick" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 205, DateTimeKind.Local).AddTicks(3574), "Skiles Group" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 206, DateTimeKind.Local).AddTicks(680), "Herman, Hauck and Hayes" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 206, DateTimeKind.Local).AddTicks(1878), "Kertzmann and Sons" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 206, DateTimeKind.Local).AddTicks(3920), "Wilkinson, Kunde and Rodriguez" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 219, DateTimeKind.Local).AddTicks(6649));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 219, DateTimeKind.Local).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 219, DateTimeKind.Local).AddTicks(9857));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 219, DateTimeKind.Local).AddTicks(9935));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(3));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(68));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(132));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(196));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(343));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(406));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(472));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(536));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(597));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(656));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(721));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(794));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(855));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(914));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 220, DateTimeKind.Local).AddTicks(973));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 165, DateTimeKind.Local).AddTicks(9340), "Jenifer_Hettinger76@yahoo.com", 1, "Elijah37" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 166, DateTimeKind.Local).AddTicks(9199), "Morris.Corkery@gmail.com", 1, "Tobin3" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 166, DateTimeKind.Local).AddTicks(9807), "Cierra58@yahoo.com", "Makenna17" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(121), "Jordane_Prohaska96@hotmail.com", 0, "Breana_Weber39" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(514), "Roslyn16@gmail.com", 1, "Cruz53" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(766), "Haylie29@gmail.com", "Monroe.Cremin" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(1016), "Luigi_Gottlieb@hotmail.com", 1, "Daija.Bernhard71" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(1361), "Ruth20@hotmail.com", 0, "Deven.Hilpert" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(1619), "Francis_Conn14@gmail.com", 0, "Hazle.Bode" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(1936), "Unique.Kling@hotmail.com", "Mittie_Kihn78" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5073));

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5101), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5107) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5113), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5119), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5124), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5130), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5136), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5142), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5148), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5153), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5159), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5165), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5170), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5176), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5182), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5188), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5193), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5199), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5205), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5210), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5216), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5222), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5228), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5233), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5239), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5245), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5252), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5257), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5263), 3 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 222, DateTimeKind.Local).AddTicks(5765));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1053));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1252));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1296));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1336));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1374));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1411));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1446));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1480));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(1517));

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserId",
                table: "AspNetUsers",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Users",
                newName: "PasswordHash");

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

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(5606), "Davonte", "Weber" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6018), "Prince", "Jaskolski" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6065), "Nia", "Wiegand" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6095), "Cecilia", "Gaylord" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6128), "Jeanette", "Jakubowski" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6155), "Garett", "Dickinson" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6183), "Annetta", "Senger" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6214), "Meghan", "Pacocha" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6241), "Dominique", "Mraz" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 596, DateTimeKind.Local).AddTicks(6268), "Trevor", "Grimes" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5056) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5083) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5088) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5118) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5122) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5130) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5148) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5151) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5154) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5183) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5187) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5204) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5221) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5224) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5239) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5243) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5249) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5282) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5288) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5312) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5317) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5321) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5344) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5366) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5395) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5419) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5424) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5447) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5453) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5478) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5484) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5488) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5561) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5585) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5594) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5599) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5622) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5628) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5632) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5656) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5661) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5665) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5695) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5719) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5725) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5730) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5754) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5759) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5763) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5787) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5792) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5797) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5819) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5843) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5849) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5854) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5878) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5883) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5904) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5996) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6000) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6038) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6043) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6048) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6078) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6084) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6107) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 618, DateTimeKind.Local).AddTicks(9372));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(3140));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(3638));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(4052));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(4422));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(4648));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(4943));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(5313));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(5542));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(5893));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(6176));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(6525));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(6770));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(7060));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(7380));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(7676));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(8027));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(8354));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(8652));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(9116));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(9405));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 619, DateTimeKind.Local).AddTicks(9778));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(87));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(362));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(873));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(1195));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(1468));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(1860));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(2189));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(2518));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 592, DateTimeKind.Local).AddTicks(9844), "Latin" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 593, DateTimeKind.Local).AddTicks(2220), "World" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 593, DateTimeKind.Local).AddTicks(2326), "Latin" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 593, DateTimeKind.Local).AddTicks(2348), "Funk" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 593, DateTimeKind.Local).AddTicks(2364), "Non Music" });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(7260));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9372));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9472));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9499));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9519));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9539));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9559));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9580));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9601));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9621));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9641));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9661));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9683));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9703));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9723));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9742));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9763));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9782));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9803));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 626, DateTimeKind.Local).AddTicks(9823));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 623, DateTimeKind.Local).AddTicks(5068));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2432));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2578));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2617));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2644));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2670));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2696));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2720));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2745));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 624, DateTimeKind.Local).AddTicks(2768));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 600, DateTimeKind.Local).AddTicks(3870), "Luettgen and Sons" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 600, DateTimeKind.Local).AddTicks(7233), "Spinka Group" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 600, DateTimeKind.Local).AddTicks(7853), "Runte - Fisher" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 616, DateTimeKind.Local).AddTicks(846), "Franecki, Kuhn and Little" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 616, DateTimeKind.Local).AddTicks(1495), "Satterfield - Hane" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(5937));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(8364));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(8593));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(8671));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(8736));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(8796));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(8857));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(8918));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(8977));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9034));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9102));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9165));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9222));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9280));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9336));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9396));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9453));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9508));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9576));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 629, DateTimeKind.Local).AddTicks(9634));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 588, DateTimeKind.Local).AddTicks(5852), "Domenic.Kling@gmail.com", "Kayley", "Kuvalis", "HashedPassword", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 588, DateTimeKind.Local).AddTicks(9678), "Regan.Kuvalis@yahoo.com", "Fern", "Waelchi", "HashedPassword", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(42), "Garnett_Murray@hotmail.com", "Beth", "Conn", "HashedPassword" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(259), "Fabiola27@yahoo.com", "Anita", "Senger", "HashedPassword", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(400), "Murray46@yahoo.com", "Susana", "Hansen", "HashedPassword", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(613), "Leora_Kihn@yahoo.com", "Beau", "Kuvalis", "HashedPassword" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(767), "Keegan.Sporer7@hotmail.com", "Lera", "Anderson", "HashedPassword", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(1027), "Alfonso_Davis@yahoo.com", "Dejon", "Nicolas", "HashedPassword", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(1147), "Gregg.Haley@hotmail.com", "Tevin", "Dare", "HashedPassword", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "PasswordHash" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(1252), "Webster13@hotmail.com", "Hudson", "Kuhlman", "HashedPassword" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9383));

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9399), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9402) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9406), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9409), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9412), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9415), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9419), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9422), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9425), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9428), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9431), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9434), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9437), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9440), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9443), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9447), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9450), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9453), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9456), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9459), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9463), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9466), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9469), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9472), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9486), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9490), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9493), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9496), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9499), 7 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(3313));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(6928));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(7045));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(7072));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(7093));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(7116));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(7137));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(7159));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(7179));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(7198));
        }
    }
}
