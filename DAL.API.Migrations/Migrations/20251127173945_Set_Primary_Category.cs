using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.API.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class Set_Primary_Category : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 7, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5056), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 4, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5118), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 8, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5148), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 5, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5183), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 28, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5204), true });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 17, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5221), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5239), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 23, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5282), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5312), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 29, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5344), true });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 18, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5366), true });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 1, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5390), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 11, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5419), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 2, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5447), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 24, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5478), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 15, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5561), true });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 9, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5585), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5622), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5656), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 19, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5695), true });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 14, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5719), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 25, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5754), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 12, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5787), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5819), true });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5843), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 13, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5878), true });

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
                columns: new[] { "Created", "IsPrimary" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5904), true });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(5996));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6000));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6038), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 3, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6078), true });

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
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 6, new DateTime(2025, 11, 27, 18, 39, 43, 620, DateTimeKind.Local).AddTicks(6107), true });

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
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 39, 43, 593, DateTimeKind.Local).AddTicks(2348));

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
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 588, DateTimeKind.Local).AddTicks(5852), "Domenic.Kling@gmail.com", "Kayley", "Kuvalis", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 588, DateTimeKind.Local).AddTicks(9678), "Regan.Kuvalis@yahoo.com", "Fern", "Waelchi", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(42), "Garnett_Murray@hotmail.com", "Beth", "Conn" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(259), "Fabiola27@yahoo.com", "Anita", "Senger", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(400), "Murray46@yahoo.com", "Susana", "Hansen" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(613), "Leora_Kihn@yahoo.com", "Beau", "Kuvalis", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(767), "Keegan.Sporer7@hotmail.com", "Lera", "Anderson", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(1027), "Alfonso_Davis@yahoo.com", "Dejon", "Nicolas", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(1147), "Gregg.Haley@hotmail.com", "Tevin", "Dare", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 589, DateTimeKind.Local).AddTicks(1252), "Webster13@hotmail.com", "Hudson", "Kuhlman" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9383), 9 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9402), 3 });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9447) });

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
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9466), 5 });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 27, 18, 39, 43, 632, DateTimeKind.Local).AddTicks(9472) });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(6749), "Eleanora", "Fadel" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7140), "Joana", "Koch" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7188), "Pete", "Hahn" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7221), "Amber", "Batz" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7253), "Berenice", "Nienow" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7279), "Schuyler", "Kuphal" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7304), "Carlos", "Huel" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7328), "Cleo", "Jacobson" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7353), "Brannon", "Turner" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 633, DateTimeKind.Local).AddTicks(7384), "Hadley", "Gleichner" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 18, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(7972), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8003) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8007) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 1, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8034), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8038) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8045) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8064), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8068) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8071) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 15, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8101), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8105) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 3, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8121), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 25, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8135), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8138) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 29, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8153), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8156) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8159) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 12, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8175), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8178) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8192), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8195) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8199) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 23, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8214), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 13, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8229), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 19, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8243), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8246) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 6, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8260), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8263) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8278), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8281) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8295), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8298) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8301) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 7, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8326), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 17, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8340), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8344) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8347) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8362), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8365) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8368) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8382), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8385) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8389) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 4, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8403), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 5, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8417), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8420) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8424) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 2, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8440), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8443) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8447) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 28, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8461), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8464) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8467) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 14, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8481), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8496), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8499) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8502) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 24, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8517), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8520) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "Created", "IsPrimary" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8534), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8538));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8541));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 11, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8555), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8558) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8561) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 8, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8586), false });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8589) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created", "IsPrimary" },
                values: new object[] { 9, new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(8603), false });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(2439));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(6116));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(6599));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(7028));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(7397));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(7614));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(7908));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(8298));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(8523));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(8879));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(9175));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(9544));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 651, DateTimeKind.Local).AddTicks(9781));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(78));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(477));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(812));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(1167));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(1494));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(1799));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(2243));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(2543));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(2929));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(3243));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(3525));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(3878));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(4196));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(4475));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(4877));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 652, DateTimeKind.Local).AddTicks(5551));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 630, DateTimeKind.Local).AddTicks(5179), "Blues" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 630, DateTimeKind.Local).AddTicks(7262), "Non Music" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 630, DateTimeKind.Local).AddTicks(7361), "World" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 630, DateTimeKind.Local).AddTicks(7383));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 630, DateTimeKind.Local).AddTicks(7512), "Jazz" });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(3678));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5692));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5789));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5818));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5839));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5859));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5879));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5901));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5922));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5943));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5964));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(5985));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(6006));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(6026));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(6048));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(6068));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(6088));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(6108));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(6129));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 658, DateTimeKind.Local).AddTicks(6149));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 655, DateTimeKind.Local).AddTicks(4310));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1075));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1224));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1261));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1287));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1312));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1336));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1362));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1388));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 656, DateTimeKind.Local).AddTicks(1412));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 636, DateTimeKind.Local).AddTicks(5492), "Schaefer - Schinner" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 636, DateTimeKind.Local).AddTicks(8494), "Hirthe and Sons" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 637, DateTimeKind.Local).AddTicks(983), "Hane - Mann" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 637, DateTimeKind.Local).AddTicks(1610), "Langworth Group" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 637, DateTimeKind.Local).AddTicks(2209), "Upton and Sons" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 660, DateTimeKind.Local).AddTicks(8366));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(560));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(762));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(835));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(916));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(974));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1035));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1097));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1155));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1212));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1269));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1329));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1399));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1460));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1516));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1575));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1633));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1689));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1744));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 661, DateTimeKind.Local).AddTicks(1800));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 626, DateTimeKind.Local).AddTicks(7916), "Cara.Conn@hotmail.com", "Cory", "Wolff", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(2058), "Kyle.Feil43@hotmail.com", "Myrtie", "Lang", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(2427), "Augustine_Miller@gmail.com", "Aida", "Powlowski" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(2585), "Amos56@yahoo.com", "Kathleen", "Stanton", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(2798), "Emmet.Wehner@hotmail.com", "Twila", "Farrell" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(2929), "Freeda.Gerhold@gmail.com", "Reese", "Yost", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(3050), "Ashlynn_Brekke15@hotmail.com", "Meaghan", "Keebler", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(3179), "Maiya_Renner@hotmail.com", "Ophelia", "Armstrong", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "FirstName", "LastName", "Role" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(3384), "Brant71@hotmail.com", "Monica", "King", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "FirstName", "LastName" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 627, DateTimeKind.Local).AddTicks(3497), "Hipolito.Gutmann21@hotmail.com", "Vivienne", "Marquardt" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9515), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9529), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9532), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9535), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9538), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9541), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9544), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9547), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9551), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9554), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9557), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9560), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9563), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9567), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9570), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9573), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9577) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9580), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9583), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9586), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9589), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9592), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9595), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9598), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9601) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9604), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9607), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9611), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9614), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(9617), 9 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(3729));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7149));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7259));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7287));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7310));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7330));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7350));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7369));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7388));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 11, 27, 18, 35, 55, 663, DateTimeKind.Local).AddTicks(7407));
        }
    }
}
