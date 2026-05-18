using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.API.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddGiftCardSupportWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GiftCardCouponId",
                table: "Orders",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "GiftCards",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiftCards", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GiftCardCoupons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    GiftCardId = table.Column<int>(type: "INTEGER", nullable: false),
                    Code = table.Column<string>(type: "TEXT", nullable: false),
                    IsUsed = table.Column<bool>(type: "INTEGER", nullable: false),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: true),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiftCardCoupons", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiftCardCoupons_GiftCards_GiftCardId",
                        column: x => x.GiftCardId,
                        principalTable: "GiftCards",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiftCardCoupons_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3505), "Manley", "Mraz" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3790), "Antonette", "Hilll" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3827), "Providenci", "Lebsack" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3896), "Maurine", "Moore" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3915), "Lorna", "Casper" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3933), "Alexandro", "Mertz" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3950), "Martina", "O'Keefe" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3973), "Oma", "Block" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(3989), "Damaris", "Konopelski" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 996, DateTimeKind.Local).AddTicks(4007), "Annabelle", "Schamberger" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7108) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7121) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7123) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7132) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7134) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7138) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7145) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7147) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7149) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7156) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7158) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7165) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7172) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7174) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7180) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7182) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7184) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7191) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7192) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7199) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7201) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7203) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7209) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7252) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7261) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7263) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7269) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7271) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7278) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7279) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7286) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7287) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7289) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7297) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7304) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7305) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7307) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7313) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7314) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7316) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7323) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7325) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7326) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7332) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7339) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7341) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7342) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7349) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7350) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7352) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7393) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7395) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7396) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7404) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7411) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7412) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7414) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7421) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7428) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7431) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7437) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7438) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7447) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7449) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7456) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 48, 999, DateTimeKind.Local).AddTicks(7604));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 48, 999, DateTimeKind.Local).AddTicks(9625));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 48, 999, DateTimeKind.Local).AddTicks(9946));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(242));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(819));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(939));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(1135));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(1379));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(1498));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(1711));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(1922));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(2163));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(2286));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(2473));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(2665));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(2864));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(3080));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(3247));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(3442));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(3625));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(3814));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(4073));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(4227));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(4397));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(4597));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(4781));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(4911));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(5132));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(5321));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(5510));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 994, DateTimeKind.Local).AddTicks(5121), "Soul" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 994, DateTimeKind.Local).AddTicks(6176), "Jazz" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 994, DateTimeKind.Local).AddTicks(6229), "Metal" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 994, DateTimeKind.Local).AddTicks(6242), "Hip Hop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 994, DateTimeKind.Local).AddTicks(6252), "Country" });

            migrationBuilder.InsertData(
                table: "GiftCards",
                columns: new[] { "Id", "Amount", "Created", "Name", "ValidFrom", "ValidTo" },
                values: new object[,]
                {
                    { 1, 100m, new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(481), "Ergonomic Ergonomic Soft Hat Gift Card", new DateTime(2025, 12, 1, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 1, 30, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) },
                    { 2, 25m, new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(2301), "Handmade Gorgeous Granite Bike Gift Card", new DateTime(2025, 11, 12, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 1, 8, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) },
                    { 3, 200m, new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(2397), "Rustic Handmade Concrete Salad Gift Card", new DateTime(2025, 11, 17, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 1, 20, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) },
                    { 4, 100m, new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(2431), "Awesome Fantastic Metal Towels Gift Card", new DateTime(2025, 11, 28, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 4, 27, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) },
                    { 5, 50m, new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(2467), "Fantastic Gorgeous Metal Bike Gift Card", new DateTime(2025, 11, 21, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 2, 12, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) }
                });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(3061));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4245));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4295));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4314));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4326));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4337));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4347));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4358));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4368));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4380));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4389));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4399));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4408));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4485));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4497));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4507));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4516));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4526));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4537));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 4, DateTimeKind.Local).AddTicks(4546));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(3441), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7091), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7167), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7253), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7268), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7282), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7295), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7310), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7323), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7337), null });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 997, DateTimeKind.Local).AddTicks(8789), "Glover, Reynolds and Flatley" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 998, DateTimeKind.Local).AddTicks(1005), "Kemmer - Larkin" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 998, DateTimeKind.Local).AddTicks(1339), "Schowalter - Waters" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 998, DateTimeKind.Local).AddTicks(1594), "Dicki - Padberg" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 998, DateTimeKind.Local).AddTicks(1716), "Beer - Walker" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 5, DateTimeKind.Local).AddTicks(8511));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 5, DateTimeKind.Local).AddTicks(9622));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 5, DateTimeKind.Local).AddTicks(9738));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 5, DateTimeKind.Local).AddTicks(9840));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 5, DateTimeKind.Local).AddTicks(9886));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 5, DateTimeKind.Local).AddTicks(9925));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 5, DateTimeKind.Local).AddTicks(9963));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(1));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(37));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(71));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(102));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(204));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(239));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(271));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(305));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(343));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(379));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(413));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(447));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 6, DateTimeKind.Local).AddTicks(525));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 992, DateTimeKind.Local).AddTicks(6778), "Jon_Champlin93@gmail.com", "Kobe12" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 992, DateTimeKind.Local).AddTicks(9658), "Trevor_Hartmann@hotmail.com", "Pascale25" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 992, DateTimeKind.Local).AddTicks(9826), "Elyssa_Heaney96@yahoo.com", 0, "Thalia.Feest48" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 992, DateTimeKind.Local).AddTicks(9922), "Wyatt99@yahoo.com", 1, "Malachi.McClure56" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 993, DateTimeKind.Local).AddTicks(67), "Hayden.Cartwright68@hotmail.com", 0, "Mohammad.Huel83" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 993, DateTimeKind.Local).AddTicks(160), "Clemens48@hotmail.com", "Shayne_Stanton74" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 993, DateTimeKind.Local).AddTicks(278), "Beaulah_Dooley@hotmail.com", "Moshe.Howell35" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 993, DateTimeKind.Local).AddTicks(364), "Nolan25@gmail.com", 1, "Lenna.Harber41" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 993, DateTimeKind.Local).AddTicks(438), "Kellen.Mitchell70@yahoo.com", 1, "Jacques66" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 993, DateTimeKind.Local).AddTicks(550), "Neva_Trantow@gmail.com", 0, "Dessie_Gibson14" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6923), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6928), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6930), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6932), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6933), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6935), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6936), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6937) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6939), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6940), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6942), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6943), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6944), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6946), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6947), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6949), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6951), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6952), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6953), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6955), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6956), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6958), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6959), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6960), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6962), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6963), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6964), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6966), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6967), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6968), 9 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(3888));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5544));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5601));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5615));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5628));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5639));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5650));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5661));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5672));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(5681));

            migrationBuilder.InsertData(
                table: "GiftCardCoupons",
                columns: new[] { "Id", "Code", "Created", "GiftCardId", "IsUsed", "OrderId" },
                values: new object[,]
                {
                    { 1, "ERGONO01-001", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5098), 1, false, null },
                    { 2, "ERGONO01-002", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5151), 1, false, null },
                    { 3, "ERGONO01-003", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5158), 1, false, null },
                    { 4, "HANDMA02-001", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5166), 2, false, null },
                    { 5, "HANDMA02-002", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5172), 2, false, null },
                    { 6, "RUSTIC03-001", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5180), 3, false, null },
                    { 7, "RUSTIC03-002", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5186), 3, false, null },
                    { 8, "AWESOM04-001", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5259), 4, false, null },
                    { 9, "AWESOM04-002", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5265), 4, false, null },
                    { 10, "AWESOM04-003", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5273), 4, false, null },
                    { 11, "AWESOM04-004", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5278), 4, false, null },
                    { 12, "AWESOM04-005", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5284), 4, false, null },
                    { 13, "FANTAS05-001", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5290), 5, false, null },
                    { 14, "FANTAS05-002", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5296), 5, false, null },
                    { 15, "FANTAS05-003", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5301), 5, false, null },
                    { 16, "FANTAS05-004", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5306), 5, false, null },
                    { 17, "FANTAS05-005", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5311), 5, false, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_GiftCardCouponId",
                table: "Orders",
                column: "GiftCardCouponId");

            migrationBuilder.CreateIndex(
                name: "IX_GiftCardCoupons_GiftCardId",
                table: "GiftCardCoupons",
                column: "GiftCardId");

            migrationBuilder.CreateIndex(
                name: "IX_GiftCardCoupons_OrderId",
                table: "GiftCardCoupons",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_GiftCardCoupons_GiftCardCouponId",
                table: "Orders",
                column: "GiftCardCouponId",
                principalTable: "GiftCardCoupons",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Orders_GiftCardCoupons_GiftCardCouponId",
                table: "Orders");

            migrationBuilder.DropTable(
                name: "GiftCardCoupons");

            migrationBuilder.DropTable(
                name: "GiftCards");

            migrationBuilder.DropIndex(
                name: "IX_Orders_GiftCardCouponId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "GiftCardCouponId",
                table: "Orders");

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 165, DateTimeKind.Local).AddTicks(9340), "Jenifer_Hettinger76@yahoo.com", "Elijah37" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 166, DateTimeKind.Local).AddTicks(9199), "Morris.Corkery@gmail.com", "Tobin3" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 166, DateTimeKind.Local).AddTicks(9807), "Cierra58@yahoo.com", 1, "Makenna17" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(1016), "Luigi_Gottlieb@hotmail.com", "Daija.Bernhard71" });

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 57, 14, 167, DateTimeKind.Local).AddTicks(1936), "Unique.Kling@hotmail.com", 1, "Mittie_Kihn78" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5073), 9 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5107), 3 });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 11, 28, 18, 57, 14, 223, DateTimeKind.Local).AddTicks(5136) });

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
        }
    }
}
