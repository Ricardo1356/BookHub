using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.MVC.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class Identity_User : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocalIdentityUsers_Users_UserId",
                table: "LocalIdentityUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_LocalIdentityUsers",
                table: "LocalIdentityUsers");

            migrationBuilder.RenameTable(
                name: "LocalIdentityUsers",
                newName: "AspNetUsers");

            migrationBuilder.RenameIndex(
                name: "IX_LocalIdentityUsers_UserId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers",
                column: "Id");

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

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2399), "Desmond", "Kris" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2790), "Karolann", "Jenkins" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2836), "Ludwig", "Rohan" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2864), "Michel", "Doyle" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2890), "Taryn", "Reynolds" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2914), "Jarrett", "Hermann" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2940), "Vivianne", "Spencer" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2964), "Kaleigh", "Collier" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(2989), "Fannie", "Miller" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 155, DateTimeKind.Local).AddTicks(3014), "Rosella", "Ratke" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2326) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2355) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2359) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2384) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2389) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2396) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2425) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2429) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2433) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2451) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2455) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2471) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2487) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2491) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2507) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2511) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2515) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2533) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2537) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2553) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2557) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2560) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2576) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2591) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2607) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2611) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2627) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2630) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2647) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2651) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2667) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2670) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2674) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2702) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2718) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2721) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2725) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2741));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2745));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2748));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2765) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2768) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2772) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2788) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2805) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2808) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2812) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2828) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2832) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2835) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2851) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2855) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2859) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2874) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2891) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2894) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2898) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2914) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2917) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2934) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2937) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2941) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2965) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2969) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2973) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2991) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2994) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(3010) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 161, DateTimeKind.Local).AddTicks(6822));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(310));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(812));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(1234));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(1597));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(1824));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(2119));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(2501));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(2729));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(3080));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(3536));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(3916));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(4155));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(4450));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(4774));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(5080));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(5433));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(5772));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(6092));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(6411));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(6686));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(7063));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(7377));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(7652));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(8000));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(8306));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(8582));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(8978));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(9356));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(9696));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 152, DateTimeKind.Local).AddTicks(6705), "Classical" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 152, DateTimeKind.Local).AddTicks(8825), "Funk" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 152, DateTimeKind.Local).AddTicks(8924));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 152, DateTimeKind.Local).AddTicks(8945), "Pop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 152, DateTimeKind.Local).AddTicks(8964), "Rap" });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 169, DateTimeKind.Local).AddTicks(8677));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1020));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1118));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1145));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1166));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1187));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1207));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1227));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1248));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1269));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1306));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1328));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1348));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1367));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1386));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1404));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1426));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1445));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1464));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 170, DateTimeKind.Local).AddTicks(1483));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 166, DateTimeKind.Local).AddTicks(4457));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(1694));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(1850));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(1886));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(1913));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(1940));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(1966));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(1991));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(2015));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 167, DateTimeKind.Local).AddTicks(2039));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 157, DateTimeKind.Local).AddTicks(9881), "Hilll, Herman and Mohr" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 158, DateTimeKind.Local).AddTicks(3687), "Will, Mayer and Cummerata" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 158, DateTimeKind.Local).AddTicks(4546), "Pagac - Dicki" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 158, DateTimeKind.Local).AddTicks(4772), "Hagenes, Lueilwitz and Walsh" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 158, DateTimeKind.Local).AddTicks(5074), "Wolff LLC" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 172, DateTimeKind.Local).AddTicks(7270));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(803));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1141));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1237));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1303));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1362));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1425));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1489));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1547));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1603));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1683));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1746));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1805));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1861));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1919));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(1978));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(2036));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(2091));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(2163));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 173, DateTimeKind.Local).AddTicks(2220));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 149, DateTimeKind.Local).AddTicks(6465), "Rose_Leuschke58@hotmail.com", "Leila.Shanahan20" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(1011), "Laila98@yahoo.com", 1, "Kory_Keeling69" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(1302), "Keely89@gmail.com", "Georgiana5" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(1471), "Gerry.Langosh58@hotmail.com", 1, "Maxime_Hagenes" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(1649), "Micah_Kuhic@gmail.com", 0, "Ulises_Ratke" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(1794), "Estel45@gmail.com", 0, "Maryjane49" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(1959), "Rebeca4@hotmail.com", 1, "Jaden.Denesik51" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(2108), "Lavina73@gmail.com", 0, "Yasmine_Braun" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(2255), "Cielo_Schultz@gmail.com", 1, "Ebba_Erdman83" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(2420), "Jany62@hotmail.com", "Theodore20" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3266), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3281), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3284), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3287), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3291) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3294), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3297) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3300), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3303), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3306), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3309), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3313), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3316), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3319), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3322), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3325), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3328), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3331), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3334), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3337), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3340), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3343), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3346), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3349), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3353), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3356), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3359), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3362), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3365), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3368), 6 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 175, DateTimeKind.Local).AddTicks(6847));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(833));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(951));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(979));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(1001));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(1024));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(1045));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(1065));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(1084));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(1103));

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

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

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Users_UserId",
                table: "AspNetUsers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Users_UserId",
                table: "AspNetUsers");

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

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "EmailIndex",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "UserNameIndex",
                table: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "LocalIdentityUsers");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_UserId",
                table: "LocalIdentityUsers",
                newName: "IX_LocalIdentityUsers_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_LocalIdentityUsers",
                table: "LocalIdentityUsers",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(7788), "Brandi", "Bahringer" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8384), "Juliana", "Murray" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8451), "Robert", "Gusikowski" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8530), "Sydnie", "Donnelly" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8573), "Alisha", "Witting" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8611), "Elijah", "Stiedemann" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8647), "Cristina", "Douglas" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8682), "Shany", "Bartoletti" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8721), "Breanne", "Harris" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 409, DateTimeKind.Local).AddTicks(8777), "Lonzo", "Powlowski" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3243) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3290) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3295) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3328) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3333) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3342) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3364) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3369) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3373) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3402) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3406) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3428) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3449) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3454) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3476) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3481) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3485) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3509) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3514) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3535) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3540) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3551) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3583) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3607) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3630) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3634) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3655) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3660) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3680) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3684) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3716) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3720) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3725) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3792) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3816) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3820) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3825) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3846));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3850));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3855));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3876) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3881) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3885) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3905) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3924) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3929) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3933) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3954) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3958) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3962) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3994) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(3999) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4003) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4025) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4046) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4051) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4055) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4076) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4081) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4101) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4106) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4110) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4131) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4136) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4140) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4176) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4181) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 30, 7, 420, DateTimeKind.Local).AddTicks(4224) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(616));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(4993));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(5658));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(6547));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(7137));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(7471));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(7967));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(8539));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(8880));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(9399));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 418, DateTimeKind.Local).AddTicks(9851));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(606));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(962));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(1395));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(1868));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(2373));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(2906));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(3397));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(3856));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(4333));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(4779));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(5332));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(5790));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(6434));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(6965));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(7426));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(7817));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(8419));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(8914));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 419, DateTimeKind.Local).AddTicks(9415));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 406, DateTimeKind.Local).AddTicks(4657), "Hip Hop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 406, DateTimeKind.Local).AddTicks(6982), "Metal" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 406, DateTimeKind.Local).AddTicks(7119));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 406, DateTimeKind.Local).AddTicks(7192), "Electronic" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 406, DateTimeKind.Local).AddTicks(7218), "Stage And Screen" });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(1077));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(3908));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4038));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4075));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4102));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4132));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4178));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4210));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4239));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4265));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4313));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4342));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4371));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4398));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4424));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4450));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4478));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4506));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4533));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 429, DateTimeKind.Local).AddTicks(4560));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 423, DateTimeKind.Local).AddTicks(5608));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(4721));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(4954));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(5010));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(5049));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(5086));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(5135));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(5174));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(5208));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 424, DateTimeKind.Local).AddTicks(5243));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 412, DateTimeKind.Local).AddTicks(5342), "Jacobi, Johns and Weissnat" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 412, DateTimeKind.Local).AddTicks(8980), "Frami - Kihn" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 412, DateTimeKind.Local).AddTicks(9688), "Hills, Anderson and Schmitt" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 413, DateTimeKind.Local).AddTicks(464), "Lang, Lindgren and Schowalter" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 413, DateTimeKind.Local).AddTicks(969), "Doyle, Stokes and Kuhic" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 432, DateTimeKind.Local).AddTicks(9275));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(2271));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(2546));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(2655));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(2756));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(2850));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(2943));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3033));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3120));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3206));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3330));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3425));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3514));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3601));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3689));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3781));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3869));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(3951));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(4047));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 433, DateTimeKind.Local).AddTicks(4129));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 402, DateTimeKind.Local).AddTicks(6897), "Amber20@yahoo.com", "Maryse.Stanton69" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(2467), "Salvatore_Gottlieb@hotmail.com", 0, "Myles1" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(2948), "Bo.Strosin73@gmail.com", "Tito92" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(5136), "Katheryn.Stark11@hotmail.com", 0, "Cortez_Stoltenberg" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(5531), "Neoma_Jast34@hotmail.com", 1, "Jensen.Blick" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(5787), "Rosalia14@yahoo.com", 1, "Ernie59" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(6147), "Josue39@yahoo.com", 0, "Sammy_Bartell" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(6474), "Lonnie_Dibbert78@gmail.com", 1, "Valentin.Nicolas98" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(6828), "Brendon_Luettgen@hotmail.com", 0, "Bert_Zulauf" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 30, 7, 403, DateTimeKind.Local).AddTicks(7054), "Maxie.Okuneva77@yahoo.com", "Turner_Walker" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9601), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9643), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9647), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9650), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9654) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9658), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9662) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9666), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9669), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9673), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9676), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9680), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9683), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9687), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9691), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9694), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9698), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9702), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9705), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9709), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9712), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9716), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9720), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9723), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9727), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9730), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9734), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9737), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9741), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(9745), 5 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(2013));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(5933));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(6096));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(6137));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(6171));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(6202));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(6233));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(6262));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(6293));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 30, 7, 436, DateTimeKind.Local).AddTicks(6321));

            migrationBuilder.AddForeignKey(
                name: "FK_LocalIdentityUsers_Users_UserId",
                table: "LocalIdentityUsers",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
