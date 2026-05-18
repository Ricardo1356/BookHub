using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.MVC.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddGiftCardCouponToOrder : Migration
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
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(3870), "Laverna", "Kihn" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(3950), "Hilario", "Anderson" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(3970), "Omari", "Feest" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(3980), "Tyra", "Feest" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(4000), "Cora", "Stracke" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(4010), "Kayley", "Lesch" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(4020), "Emmanuel", "Padberg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(4040), "Abel", "Dickinson" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(4050), "Dereck", "Connelly" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 988, DateTimeKind.Local).AddTicks(4060), "Rosie", "Wintheiser" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9330) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9340) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9340) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9350) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9350) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9380) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9410) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9410) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9410) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9420) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9420) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9420) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9430) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9450) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9450) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9470) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9470) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9480) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9480) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9480) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9490) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9490) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9500) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9500) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9500) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9510) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9510) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9510) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9510) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9510) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9520) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9530) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9530) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9530) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9540) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9540) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9540) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9550) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9550) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9550) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9560) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9560) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9570) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9570) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9580) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9580) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9580) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9580) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9590) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9590) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9590) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9590) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9600) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9600) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(9610) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(3810));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "PublishedYear" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(4850), 2013 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(4970));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(5140));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(5280));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(5350));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(5470));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(5600));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(5670));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(5810));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(5910));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6040));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6120));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6240));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6350));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6580));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6690));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6800));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6910));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(6990));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(7130));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(7230));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(7330));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(7440));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(7560));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(7640));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(7770));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(7890));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(8000));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 987, DateTimeKind.Local).AddTicks(2180), "Folk" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 987, DateTimeKind.Local).AddTicks(2770), "Rap" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 987, DateTimeKind.Local).AddTicks(2790), "Soul" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 987, DateTimeKind.Local).AddTicks(2800), "Hip Hop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 987, DateTimeKind.Local).AddTicks(2800), "Blues" });

            migrationBuilder.InsertData(
                table: "GiftCards",
                columns: new[] { "Id", "Amount", "Created", "Name", "ValidFrom", "ValidTo" },
                values: new object[,]
                {
                    { 1, 100m, new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(1700), "Ergonomic Ergonomic Soft Hat Gift Card", new DateTime(2025, 12, 23, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 2, 21, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) },
                    { 2, 25m, new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(2360), "Handmade Gorgeous Granite Bike Gift Card", new DateTime(2025, 12, 4, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 1, 30, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) },
                    { 3, 200m, new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(2400), "Rustic Handmade Concrete Salad Gift Card", new DateTime(2025, 12, 9, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 2, 11, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) },
                    { 4, 100m, new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(2420), "Awesome Fantastic Metal Towels Gift Card", new DateTime(2025, 12, 20, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 5, 19, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) },
                    { 5, 50m, new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(2440), "Fantastic Gorgeous Metal Bike Gift Card", new DateTime(2025, 12, 13, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 3, 6, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) }
                });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(6530));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(6930));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(6970));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(6970));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(6980));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(6990));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7000));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7010));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7010));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7020));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7030));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7040));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7050));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7050));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7060));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7070));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 994, DateTimeKind.Local).AddTicks(7070));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(2010), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3910), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3940), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3950), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3960), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3960), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3970), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3980), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3990), null });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "GiftCardCouponId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(4000), null });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 989, DateTimeKind.Local).AddTicks(7250), "Schroeder - Windler" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 989, DateTimeKind.Local).AddTicks(8730), "Mohr, Wolf and Smitham" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 989, DateTimeKind.Local).AddTicks(8890), "Monahan Inc" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 990, DateTimeKind.Local).AddTicks(1050), "Jones - Legros" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 990, DateTimeKind.Local).AddTicks(1160), "Upton, Stamm and Ryan" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(7640));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8070));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8110));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8130));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8150));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8170));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8190));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8210));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8230));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8260));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8280));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8300));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8320));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8330));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8350));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8370));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8390));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8430));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8450));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 995, DateTimeKind.Local).AddTicks(8470));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(3190), "Efren_Botsford87@yahoo.com", "Dahlia1" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4510), "Justyn_Walter@yahoo.com", "Darwin_Pouros" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4640), "Raphaelle64@gmail.com", "Marc54" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4710), "Berniece.Bernhard@yahoo.com", 0, "Deangelo.Hayes" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4780), "Dejuan_Kulas41@yahoo.com", 1, "Juwan68" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4840), "Luther_Lind65@hotmail.com", 1, "Jamar.Bernier" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4890), "Adela.Huel@hotmail.com", "Jamie.Wiegand" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4940), "Pinkie.Emard74@hotmail.com", "Kade_Kling43" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4990), "Thomas70@gmail.com", "Stan_OKeefe8" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 986, DateTimeKind.Local).AddTicks(10), "Rowland_Torp40@yahoo.com", "Deshaun_Auer71" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1420), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430));

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1460), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1460), 2 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(8850));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9440));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9450));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9460));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9470));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9470));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9480));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9490));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9490));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 996, DateTimeKind.Local).AddTicks(9500));

            migrationBuilder.InsertData(
                table: "GiftCardCoupons",
                columns: new[] { "Id", "Code", "Created", "GiftCardId", "IsUsed", "OrderId" },
                values: new object[,]
                {
                    { 1, "ERGONO01-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2430), 1, false, null },
                    { 2, "ERGONO01-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2470), 1, false, null },
                    { 3, "HANDMA02-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2480), 2, false, null },
                    { 4, "HANDMA02-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2490), 2, false, null },
                    { 5, "HANDMA02-003", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2490), 2, false, null },
                    { 6, "RUSTIC03-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2500), 3, false, null },
                    { 7, "RUSTIC03-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2500), 3, false, null },
                    { 8, "RUSTIC03-003", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2510), 3, false, null },
                    { 9, "RUSTIC03-004", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2510), 3, false, null },
                    { 10, "AWESOM04-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2510), 4, false, null },
                    { 11, "AWESOM04-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2520), 4, false, null },
                    { 12, "AWESOM04-003", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2520), 4, false, null },
                    { 13, "FANTAS05-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2530), 5, false, null },
                    { 14, "FANTAS05-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2530), 5, false, null },
                    { 15, "FANTAS05-003", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2540), 5, false, null },
                    { 16, "FANTAS05-004", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2540), 5, false, null },
                    { 17, "FANTAS05-005", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2540), 5, false, null }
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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2741) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2745) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 28, 18, 35, 36, 163, DateTimeKind.Local).AddTicks(2748) });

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
                columns: new[] { "Created", "PublishedYear" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 162, DateTimeKind.Local).AddTicks(310), 2012 });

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
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 152, DateTimeKind.Local).AddTicks(8924), "Country" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(1011), "Laila98@yahoo.com", "Kory_Keeling69" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(1959), "Rebeca4@hotmail.com", "Jaden.Denesik51" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(2108), "Lavina73@gmail.com", "Yasmine_Braun" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 150, DateTimeKind.Local).AddTicks(2255), "Cielo_Schultz@gmail.com", "Ebba_Erdman83" });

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
                column: "Created",
                value: new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3284));

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3287), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3291), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3294), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3297), 7 });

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
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3353), 5 });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 28, 18, 35, 36, 176, DateTimeKind.Local).AddTicks(3359) });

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
        }
    }
}
