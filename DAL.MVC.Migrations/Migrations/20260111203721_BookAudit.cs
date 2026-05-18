using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.MVC.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class BookAudit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Users_EditorId",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_EditorId",
                table: "Books");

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
                name: "EditCount",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "EditorId",
                table: "Books");

            migrationBuilder.CreateTable(
                name: "AuditBooks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookId = table.Column<int>(type: "INTEGER", nullable: false),
                    EditorId = table.Column<int>(type: "INTEGER", nullable: false),
                    EditCount = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditBooks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditBooks_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AuditBooks_Users_EditorId",
                        column: x => x.EditorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AuditBooks",
                columns: new[] { "Id", "BookId", "Created", "EditCount", "EditorId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8900), 0, 1 },
                    { 2, 2, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8910), 0, 2 },
                    { 3, 3, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8920), 0, 3 },
                    { 4, 4, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8920), 0, 4 },
                    { 5, 5, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8930), 0, 5 },
                    { 6, 6, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8930), 0, 6 },
                    { 7, 7, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8930), 0, 7 },
                    { 8, 8, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940), 0, 8 },
                    { 9, 9, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940), 0, 9 },
                    { 10, 10, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940), 0, 10 },
                    { 11, 11, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940), 0, 1 },
                    { 12, 12, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940), 0, 2 },
                    { 13, 13, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940), 0, 3 },
                    { 14, 14, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960), 0, 4 },
                    { 15, 15, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960), 0, 5 },
                    { 16, 16, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960), 0, 6 },
                    { 17, 17, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960), 0, 7 },
                    { 18, 18, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960), 0, 8 },
                    { 19, 19, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970), 0, 9 },
                    { 20, 20, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970), 0, 10 },
                    { 21, 21, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970), 0, 1 },
                    { 22, 22, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970), 0, 2 },
                    { 23, 23, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970), 0, 3 },
                    { 24, 24, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970), 0, 4 },
                    { 25, 25, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970), 0, 5 },
                    { 26, 26, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970), 0, 6 },
                    { 27, 27, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8980), 0, 7 },
                    { 28, 28, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8980), 0, 8 },
                    { 29, 29, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8980), 0, 9 },
                    { 30, 30, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8980), 0, 10 }
                });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(4910), "Eloisa", "Stark" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5010), "Roman", "Kessler" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5040), "Quinton", "Schaden" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5050), "Winston", "Lueilwitz" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5070), "Karen", "Kutch" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5080), "Nella", "Jast" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5090), "Kyra", "Wintheiser" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5100), "Clint", "Wolff" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5120), "Florencio", "Schuster" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 816, DateTimeKind.Local).AddTicks(5140), "Eliezer", "Strosin" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8570) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8580) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8580) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8590) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8590) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8590) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8600) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8600) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8610) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8610) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8620) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8620) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8630) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8630) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8640) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8640) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8640) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8650) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8650) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8670) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8670) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8670) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8680) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8690) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8700) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8700) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8710) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8710) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8710) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8720) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8720) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8720) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8730) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8730) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8740) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8740) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8740) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8750) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8750) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8750) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8760) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8760) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8760) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8770) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8780) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8780) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8780) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8790) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8790) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8790) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8800) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8800) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8800) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8810) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8820) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8820) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8820) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8830) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8830) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8830) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8840) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8840) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8840) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8850) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8850) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8860) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8860) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8860) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(2500));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(3690));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(3820));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(4070));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(4220));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(4290));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(4450));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(4590));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(4690));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(4840));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(4940));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(5090));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(5310));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(5550));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(5690));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(5810));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(5920));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6040));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6140));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6280));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6390));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6610));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6710));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6810));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(6950));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(7070));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 815, DateTimeKind.Local).AddTicks(3170), "Jazz" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 815, DateTimeKind.Local).AddTicks(3790), "Rap" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 815, DateTimeKind.Local).AddTicks(3810), "Country" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 815, DateTimeKind.Local).AddTicks(3810), "Stage And Screen" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 815, DateTimeKind.Local).AddTicks(3820), "Non Music" });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5440));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5440));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5450));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5450));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5460));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5460));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5470));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5480));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5480));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-001", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5490), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-002", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5490), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-003", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5500), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-001", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5500), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-002", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5510), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-003", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5510) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-004", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5520) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 827, DateTimeKind.Local).AddTicks(2110), new DateTime(2026, 1, 6, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540), new DateTime(2026, 3, 7, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 827, DateTimeKind.Local).AddTicks(3500), new DateTime(2025, 12, 18, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540), new DateTime(2026, 2, 13, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 827, DateTimeKind.Local).AddTicks(3550), new DateTime(2025, 12, 23, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540), new DateTime(2026, 2, 25, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 827, DateTimeKind.Local).AddTicks(3570), new DateTime(2026, 1, 3, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540), new DateTime(2026, 6, 2, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 827, DateTimeKind.Local).AddTicks(3590), new DateTime(2025, 12, 27, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540), new DateTime(2026, 3, 20, 20, 37, 20, 825, DateTimeKind.Utc).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(5600));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6420));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6450));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6470));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6500));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6530));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6540));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6540));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6550));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6560));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6560));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 822, DateTimeKind.Local).AddTicks(6570));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(1410));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(2910));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(2940));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(2950));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(2960));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(2970));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(2980));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(2990));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(3000));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 821, DateTimeKind.Local).AddTicks(3010));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 817, DateTimeKind.Local).AddTicks(6190), "Witting, Schulist and Kuvalis" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 817, DateTimeKind.Local).AddTicks(7090), "Romaguera and Sons" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 817, DateTimeKind.Local).AddTicks(9280), "Effertz Group" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 817, DateTimeKind.Local).AddTicks(9680), "Powlowski, Kemmer and Hoeger" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 817, DateTimeKind.Local).AddTicks(9800), "Shanahan and Sons" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(8680));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9640));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9690));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9710));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9740));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9760));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9780));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9820));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9850));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9870));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9890));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9910));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9930));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9950));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 823, DateTimeKind.Local).AddTicks(9970));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 824, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 824, DateTimeKind.Local).AddTicks(20));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 824, DateTimeKind.Local).AddTicks(40));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 824, DateTimeKind.Local).AddTicks(60));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 824, DateTimeKind.Local).AddTicks(80));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 813, DateTimeKind.Local).AddTicks(8680), "Edward.Treutel56@hotmail.com", 0, "Shany64" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(620), "Hester_Kerluke@hotmail.com", 1, "Nash.Collins" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(700), "Justyn36@yahoo.com", "Lorenz.Stanton79" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(790), "Freddie_Kirlin@yahoo.com", 1, "Daphney97" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(880), "Antone58@hotmail.com", "Vesta11" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(940), "Yasmine.Weimann@gmail.com", "Hope.Rodriguez" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(1000), "Kenny_Erdman@hotmail.com", 0, "Lia_Cruickshank" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(1050), "Chelsey_Kuhn23@yahoo.com", 0, "Luigi.Gulgowski73" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(1140), "Trisha_Blanda95@gmail.com", 1, "Demetrius67" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(1200), "Trace39@hotmail.com", 0, "Rosa92" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7500), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7510), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7510), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7510), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7510), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7510), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7510), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7510), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7540) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7540), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7540), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7540), 1 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(4220));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5650));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5670));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5680));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5710));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5720));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5730));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5730));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5740));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(5750));

            migrationBuilder.CreateIndex(
                name: "IX_AuditBooks_BookId",
                table: "AuditBooks",
                column: "BookId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditBooks_EditorId",
                table: "AuditBooks",
                column: "EditorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditBooks");

            migrationBuilder.AddColumn<int>(
                name: "EditCount",
                table: "Books",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "EditorId",
                table: "Books",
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
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(6805), 0, 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(8861), 0, 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9169), 0, 3 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9443), 0, 4 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9689), 0, 5 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9806), 0, 6 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 429, DateTimeKind.Local).AddTicks(9993), 0, 7 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(225), 0, 8 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(342), 0, 9 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(565), 0, 10 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(731), 0, 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(983), 0, 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1105), 0, 3 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1291), 0, 4 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1486), 0, 5 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1704), 0, 6 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(1926), 0, 7 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2091), 0, 8 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2273), 0, 9 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2459), 0, 10 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2631), 0, 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2838), 0, 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(2978), 0, 3 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3140), 0, 4 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3322), 0, 5 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3516), 0, 6 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3686), 0, 7 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(3900), 0, 8 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(4048), 0, 9 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 430, DateTimeKind.Local).AddTicks(4239), 0, 10 });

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
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6829));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6835));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6840));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6848));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6856));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6862));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6868));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6875));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6882));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6888));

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

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-001", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6974) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-002", new DateTime(2025, 12, 29, 12, 24, 42, 441, DateTimeKind.Local).AddTicks(6981) });

            migrationBuilder.InsertData(
                table: "GiftCardCoupons",
                columns: new[] { "Id", "Code", "Created", "GiftCardId", "IsUsed", "OrderId" },
                values: new object[,]
                {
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
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(2907));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7148));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7237));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7261));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7279));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7296));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7312));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7387));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7405));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 29, 12, 24, 42, 432, DateTimeKind.Local).AddTicks(7418));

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(4596), "Coty.Beahan@yahoo.com", 1, "Abel.Turcotte7" });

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8217), "Mckayla.Ledner67@yahoo.com", 0, "Zachary_Halvorson82" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8310), "Corene_Fritsch51@yahoo.com", "Kailyn_Stroman" });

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 29, 12, 24, 42, 422, DateTimeKind.Local).AddTicks(8516), "Derrick22@hotmail.com", 1, "Vincent_Predovic" });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7740), 1 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7751), 7 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7757), 4 });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7804) });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2025, 12, 29, 12, 24, 42, 438, DateTimeKind.Local).AddTicks(7809) });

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

            migrationBuilder.CreateIndex(
                name: "IX_Books_EditorId",
                table: "Books",
                column: "EditorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Users_EditorId",
                table: "Books",
                column: "EditorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
