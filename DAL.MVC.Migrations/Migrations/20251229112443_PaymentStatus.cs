using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.MVC.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class PaymentStatus : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(4842), "Shyann", "D'Amore" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5040), "Quinton", "Rippin" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5065), "Margarette", "Marquardt" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5085), "Denis", "Beahan" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5109), "Clementina", "Considine" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5125), "Mervin", "Okuneva" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5143), "Joe", "Hudson" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5161), "Giovanna", "Smith" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5178), "Marcelle", "Larkin" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 426, DateTimeKind.Local).AddTicks(5199), "Quentin", "Homenick" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5844) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5858) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5860) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5870) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5872) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5875) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5883) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5885) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5887) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5898) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5899) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5906) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5912) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5914) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5921) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5923) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5924) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5932) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5933) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5994) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5997) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(5998) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6005) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6012) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6019) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6021) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6027) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6029) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6036) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6038) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6044) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6046) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6048) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6055) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6062) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6064) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6066) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6073) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6074) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6076) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6083) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6084) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6086) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6092) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6099) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6101) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6102) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6160) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6162) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6164) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6171) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6172) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6174) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6180) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6186) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6188) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6190) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6197) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6198) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6205) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6207) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6208) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6215) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6217) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6218) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6226) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6227) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(6235) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(6805));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(8861));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9169));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9443));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9689));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9806));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9993));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(225));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(342));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(565));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(731));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(983));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1105));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1291));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1486));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1704));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1926));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2091));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2273));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2459));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2631));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2838));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2978));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3140));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3322));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3516));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3686));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3900));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(4048));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(4239));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 424, DateTimeKind.Local).AddTicks(8581), "Non Music" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 424, DateTimeKind.Local).AddTicks(9940), "Folk" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 424, DateTimeKind.Local).AddTicks(9990), "Pop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 425, DateTimeKind.Local).AddTicks(3), "Non Music" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 425, DateTimeKind.Local).AddTicks(12), "Electronic" });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6756));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6821));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-003", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6829), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-004", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6835), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-005", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6840), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-001", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6848), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-002", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6856), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-003", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6862), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-004", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6868), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-005", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6875), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-001", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6882), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-002", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6888), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-003", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6894), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-004", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6899), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-005", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6953), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-001", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6960), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-002", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6966), 4 });

            migrationBuilder.InsertData(
                table: "GiftCardCoupons",
                columns: new[] { "Id", "Code", "Created", "GiftCardId", "IsUsed", "OrderId" },
                values: new object[,]
                {
                    { 18, "FANTAS05-001", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6974), 5, false, null },
                    { 19, "FANTAS05-002", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6981), 5, false, null },
                    { 20, "FANTAS05-003", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6986), 5, false, null },
                    { 21, "FANTAS05-004", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6992), 5, false, null },
                    { 22, "FANTAS05-005", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6997), 5, false, null }
                });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 440, DateTimeKind.Local).AddTicks(2108), new DateTime(2025, 12, 24, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822), new DateTime(2026, 2, 22, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 440, DateTimeKind.Local).AddTicks(3973), new DateTime(2025, 12, 5, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822), new DateTime(2026, 1, 31, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 440, DateTimeKind.Local).AddTicks(4059), new DateTime(2025, 12, 10, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822), new DateTime(2026, 2, 12, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 440, DateTimeKind.Local).AddTicks(4094), new DateTime(2025, 12, 21, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822), new DateTime(2026, 5, 20, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 440, DateTimeKind.Local).AddTicks(4121), new DateTime(2025, 12, 14, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822), new DateTime(2026, 3, 7, 11, 24, 42, 438, DateTimeKind.Utc).AddTicks(7822) });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(2837));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4121));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4173));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4190));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4203));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4215));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4227));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4237));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4247));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4258));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4268));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4278));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4287));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4298));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4306));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4315));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4324));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4334));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4346));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 434, DateTimeKind.Local).AddTicks(4360));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(2907), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7148), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7237), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7261), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7279), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7296), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7312), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7387), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7405), 0 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "PaymentStatus" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7418), 0 });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 427, DateTimeKind.Local).AddTicks(8273), "Smitham - Bernhard" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 427, DateTimeKind.Local).AddTicks(9716), "Terry and Sons" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 428, DateTimeKind.Local).AddTicks(652), "Labadie Group" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 428, DateTimeKind.Local).AddTicks(1130), "Oberbrunner, Cummerata and Veum" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 428, DateTimeKind.Local).AddTicks(1287), "Crona Group" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(910));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3034));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3157));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3223));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3262));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3303));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3345));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3383));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3419));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3452));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3488));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3534));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3571));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3603));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3634));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3674));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3709));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3741));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3772));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 436, DateTimeKind.Local).AddTicks(3800));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(4596), "Coty.Beahan@yahoo.com", "Abel.Turcotte7" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(7869), "Crawford_Hickle99@gmail.com", 0, "Newell.McCullough" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8065), "Gerry.Crist39@gmail.com", "Juanita71" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8217), "Mckayla.Ledner67@yahoo.com", "Zachary_Halvorson82" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8310), "Corene_Fritsch51@yahoo.com", 0, "Kailyn_Stroman" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8433), "Danielle3@hotmail.com", "Luella.Auer78" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8516), "Derrick22@hotmail.com", "Vincent_Predovic" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8629), "Michel_Barrows@gmail.com", 1, "Henderson.Runolfsdottir44" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8731), "Mavis.Murray@hotmail.com", 0, "Hiram1" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8808), "Milton.Williamson@gmail.com", 1, "Nelson56" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7728), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7736), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7738), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7739), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7740) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7742), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7744), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7745), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7746), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7748), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7749), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7751) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7752), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7754), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7755), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7757) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7758), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7759), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7796), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7799), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7800), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7802), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7803), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7804), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7806), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7807), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7809), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7810), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7811), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7813), 10 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(3398));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5548));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5608));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5623));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5638));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5651));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5663));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5673));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5685));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(5696));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "Orders");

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
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 991, DateTimeKind.Local).AddTicks(4850));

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

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2430));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2470));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2480), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2490), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-003", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2490), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2500), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2500), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-003", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2510), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-004", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2510), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2510), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2520), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-003", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2520), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-001", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2530), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-002", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2530), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-003", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2540), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-004", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2540), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-005", new DateTime(2025, 12, 28, 12, 7, 15, 999, DateTimeKind.Local).AddTicks(2540), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(1700), new DateTime(2025, 12, 23, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 2, 21, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(2360), new DateTime(2025, 12, 4, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 1, 30, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(2400), new DateTime(2025, 12, 9, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 2, 11, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(2420), new DateTime(2025, 12, 20, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 5, 19, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 998, DateTimeKind.Local).AddTicks(2440), new DateTime(2025, 12, 13, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460), new DateTime(2026, 3, 6, 11, 7, 15, 997, DateTimeKind.Utc).AddTicks(1460) });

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
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(2010));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3910));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3940));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3950));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3960));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3960));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3970));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3980));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(3990));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 28, 12, 7, 15, 993, DateTimeKind.Local).AddTicks(4000));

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4510), "Justyn_Walter@yahoo.com", 1, "Darwin_Pouros" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4710), "Berniece.Bernhard@yahoo.com", "Deangelo.Hayes" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4840), "Luther_Lind65@hotmail.com", "Jamar.Bernier" });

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4940), "Pinkie.Emard74@hotmail.com", 0, "Kade_Kling43" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 985, DateTimeKind.Local).AddTicks(4990), "Thomas70@gmail.com", 1, "Stan_OKeefe8" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 28, 12, 7, 15, 986, DateTimeKind.Local).AddTicks(10), "Rowland_Torp40@yahoo.com", 0, "Deshaun_Auer71" });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1430), 1 });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440) });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1440) });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 8 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 12, 28, 12, 7, 15, 997, DateTimeKind.Local).AddTicks(1450), 9 });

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
        }
    }
}
