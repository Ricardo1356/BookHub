using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.API.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.AddColumn<int>(
                name: "PaymentStatus",
                table: "Orders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4253), "Elian", "Abbott" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4479), "Stevie", "O'Keefe" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4510), "Jacey", "Reynolds" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4532), "Abigale", "Wuckert" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4558), "Lysanne", "Bosco" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4580), "Lavada", "Durgan" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4602), "Matilde", "Rosenbaum" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4621), "Adriel", "Rath" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4641), "Juana", "Rodriguez" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 15, DateTimeKind.Local).AddTicks(4662), "Don", "Kuvalis" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5854) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5865) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5868) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5879));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5881));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5885));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5894) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5896) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5898) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5907) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5943) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5954) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5962) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5964) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5972));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5974));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5976));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5984) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5986) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5994) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5996) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5998) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6006) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6014));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6021) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6023) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6031) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6033) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6040) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6042) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6050) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6052) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6054) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6062) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6104) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6107) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6109) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6117) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6119) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6121) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6129) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6131) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6133) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6141) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6148) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6150) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6152) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6159) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6161) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6163) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6171) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6173) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6175) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6182) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6189) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6191) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6193) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6200) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6202) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6210) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6212) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6214) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6222) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6224) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6225) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6257) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6259) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6267) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(6084));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "PublishedYear" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(8075), 2013 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(8419));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(8779));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9071));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9203));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9393));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9639));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9775));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(34));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(265));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(547));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(692));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(903));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(1130));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(1354));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(1566));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(1803));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2018));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2231));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2438));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2662));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2889));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3084));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3315));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3501));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3656));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3914));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(4154));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(4400));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 13, DateTimeKind.Local).AddTicks(605), "Hip Hop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 13, DateTimeKind.Local).AddTicks(2331), "Classical" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 13, DateTimeKind.Local).AddTicks(2388), "Rock" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 13, DateTimeKind.Local).AddTicks(2403), "Blues" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 13, DateTimeKind.Local).AddTicks(2415), "Reggae" });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4214));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4364));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-001", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4376), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-002", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4387) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-001", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4396), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-002", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4409) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-003", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4462) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-004", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4471), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-001", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4482) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-002", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4492) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-003", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4502) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-004", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4511) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4520));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4531));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4539));

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 37, DateTimeKind.Local).AddTicks(3259), new DateTime(2025, 12, 26, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835), new DateTime(2026, 2, 24, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 37, DateTimeKind.Local).AddTicks(5837), new DateTime(2025, 12, 7, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835), new DateTime(2026, 2, 2, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 37, DateTimeKind.Local).AddTicks(5940), new DateTime(2025, 12, 12, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835), new DateTime(2026, 2, 14, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 37, DateTimeKind.Local).AddTicks(5982), new DateTime(2025, 12, 23, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835), new DateTime(2026, 5, 22, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 37, DateTimeKind.Local).AddTicks(6023), new DateTime(2025, 12, 16, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835), new DateTime(2026, 3, 9, 11, 16, 57, 35, DateTimeKind.Utc).AddTicks(835) });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 27, DateTimeKind.Local).AddTicks(7695));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 27, DateTimeKind.Local).AddTicks(9955));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(16));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(37));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(51));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(72));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(86));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(101));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(117));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(132));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(146));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(160));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(177));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(190));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(204));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(217));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(230));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(242));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(256));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 28, DateTimeKind.Local).AddTicks(267));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 23, DateTimeKind.Local).AddTicks(8413), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3777), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3875), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3898), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3917), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3934), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3951), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3967), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3984), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3998), 0 });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 17, DateTimeKind.Local).AddTicks(6917), "Collier, Swaniawski and Kutch" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 17, DateTimeKind.Local).AddTicks(9347), "Keebler - Wisozk" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 17, DateTimeKind.Local).AddTicks(9919), "Frami Group" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 18, DateTimeKind.Local).AddTicks(869), "Volkman - Brekke" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 18, DateTimeKind.Local).AddTicks(1088), "Rippin Group" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(5288));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(7977));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8132));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8193));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8245));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8298));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8349));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8398));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8442));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8553));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8595));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8642));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8693));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8734));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8777));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8823));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8872));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(8920));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(9003));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 31, DateTimeKind.Local).AddTicks(9045));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(3108), "Zena_Donnelly@yahoo.com", 0, "Aurelio44" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(7253), "Osborne_Marks@gmail.com", "Odie_Grady" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(7499), "Stacey_Kuphal53@yahoo.com", 1, "Arlo45" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(7638), "Esmeralda.Kunze88@gmail.com", "Rosella32" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(7889), "Dudley5@yahoo.com", 1, "Cristina_Christiansen4" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(8067), "Albin_Dooley53@hotmail.com", "Maybelle_Reinger1" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(8251), "Mattie.Gusikowski@gmail.com", 0, "Audie.Bradtke" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(8381), "Jeromy64@yahoo.com", 0, "Myriam_Jones49" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(8551), "Reed_Ritchie@yahoo.com", "Hunter.Reilly23" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(8683), "Emilia56@yahoo.com", 1, "Lilyan.Hauck" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(777), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(785), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(787), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(788), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(790), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(792), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(793), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(795), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(796), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(798), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(799), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(801), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(803), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(804), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(806), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(807), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(808), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(810), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(812), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(813) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(815), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(817), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(818), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(820), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(822), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(823), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(825) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(826) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(828), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(829), 3 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(7248));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9261));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9330));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9348));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9361));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9376));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9393));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9406));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9419));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 34, DateTimeKind.Local).AddTicks(9433));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "Orders");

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
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7132));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7134));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7138));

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
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7182));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7184));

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
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 0, DateTimeKind.Local).AddTicks(7252));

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
                columns: new[] { "Created", "PublishedYear" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 999, DateTimeKind.Local).AddTicks(9625), 2012 });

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

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5098));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5151));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-003", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5158), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-001", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5166) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-002", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5172), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-001", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5180) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-002", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5186) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-001", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5259), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-002", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5265) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-003", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5273) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-004", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5278) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-005", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5284) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5296));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5301));

            migrationBuilder.InsertData(
                table: "GiftCardCoupons",
                columns: new[] { "Id", "Code", "Created", "GiftCardId", "IsUsed", "OrderId" },
                values: new object[,]
                {
                    { 16, "FANTAS05-004", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5306), 5, false, null },
                    { 17, "FANTAS05-005", new DateTime(2025, 12, 6, 13, 8, 49, 10, DateTimeKind.Local).AddTicks(5311), 5, false, null }
                });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(481), new DateTime(2025, 12, 1, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 1, 30, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(2301), new DateTime(2025, 11, 12, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 1, 8, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(2397), new DateTime(2025, 11, 17, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 1, 20, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(2431), new DateTime(2025, 11, 28, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 4, 27, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 9, DateTimeKind.Local).AddTicks(2467), new DateTime(2025, 11, 21, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980), new DateTime(2026, 2, 12, 12, 8, 49, 7, DateTimeKind.Utc).AddTicks(6980) });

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
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(3441));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7091));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7167));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7253));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7268));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7282));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7295));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7310));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7323));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 6, 13, 8, 49, 2, DateTimeKind.Local).AddTicks(7337));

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 992, DateTimeKind.Local).AddTicks(6778), "Jon_Champlin93@gmail.com", 1, "Kobe12" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 992, DateTimeKind.Local).AddTicks(9922), "Wyatt99@yahoo.com", "Malachi.McClure56" });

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 993, DateTimeKind.Local).AddTicks(278), "Beaulah_Dooley@hotmail.com", 1, "Moshe.Howell35" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 48, 993, DateTimeKind.Local).AddTicks(438), "Kellen.Mitchell70@yahoo.com", "Jacques66" });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6937), 7 });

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
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6940), 1 });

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
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6949), 4 });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6955) });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6964) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 6, 13, 8, 49, 7, DateTimeKind.Local).AddTicks(6966) });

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
        }
    }
}
