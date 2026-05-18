using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.API.Migrations.Migrations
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
                    { 1, 1, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6480), 0, 1 },
                    { 2, 2, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490), 0, 2 },
                    { 3, 3, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490), 0, 3 },
                    { 4, 4, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490), 0, 4 },
                    { 5, 5, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490), 0, 5 },
                    { 6, 6, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490), 0, 6 },
                    { 7, 7, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490), 0, 7 },
                    { 8, 8, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500), 0, 8 },
                    { 9, 9, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500), 0, 9 },
                    { 10, 10, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500), 0, 10 },
                    { 11, 11, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500), 0, 1 },
                    { 12, 12, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500), 0, 2 },
                    { 13, 13, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500), 0, 3 },
                    { 14, 14, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500), 0, 4 },
                    { 15, 15, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510), 0, 5 },
                    { 16, 16, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510), 0, 6 },
                    { 17, 17, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510), 0, 7 },
                    { 18, 18, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510), 0, 8 },
                    { 19, 19, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510), 0, 9 },
                    { 20, 20, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510), 0, 10 },
                    { 21, 21, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510), 0, 1 },
                    { 22, 22, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510), 0, 2 },
                    { 23, 23, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520), 0, 3 },
                    { 24, 24, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520), 0, 4 },
                    { 25, 25, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520), 0, 5 },
                    { 26, 26, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520), 0, 6 },
                    { 27, 27, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520), 0, 7 },
                    { 28, 28, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520), 0, 8 },
                    { 29, 29, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520), 0, 9 },
                    { 30, 30, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6530), 0, 10 }
                });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4010), "Nestor", "Dickinson" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4090), "Karianne", "Runte" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4120), "Easton", "Cormier" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4130), "Caden", "Roob" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4140), "Wiley", "Larkin" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4150), "Lucie", "Dicki" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4170), "Alena", "Prohaska" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4200), "Arjun", "Bauch" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4260), "Evelyn", "Rempel" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 453, DateTimeKind.Local).AddTicks(4270), "Aurore", "Dickens" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6150) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6150) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6150) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6160) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6170) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6170) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6180) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6180) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6180) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6200) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6200) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6210) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6220) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6220) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6220) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6230) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6230) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6230) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6240) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6240) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6240) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6240) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6250) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6260) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6270) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6270) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6270) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6270) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6280) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6280) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6290) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6290) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6290) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6300) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6310) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6310) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6310) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6320) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6320) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6320) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6330) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6330) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6330) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6340) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6350));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6350));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6350));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6380) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6380) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6380) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6380) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6410) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6430) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6430) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6440) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(300));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(1410));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(1530));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(1690));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(1840));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(1910));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(2030));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(2160));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(2230));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(2460));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(2550));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(2720));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(2800));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(2930));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(3100));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(3190));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(3430));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(3530));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(3650));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(3740));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(3900));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(4020));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(4110));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(4230));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(4330));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(4420));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(4550));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(4660));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(4780));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 451, DateTimeKind.Local).AddTicks(8050), "Electronic" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 451, DateTimeKind.Local).AddTicks(8590), "Funk" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 451, DateTimeKind.Local).AddTicks(8600), "Reggae" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 451, DateTimeKind.Local).AddTicks(8610), "Pop" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 451, DateTimeKind.Local).AddTicks(8630), "Hip Hop" });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5080));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5170));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5170));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5180));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-003", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5180), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-004", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5190), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-005", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5190), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-001", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5200) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-002", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5200), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-003", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5210), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-004", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5210), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Created" },
                values: new object[] { "AWESOM04-001", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5220) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-002", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5220), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-001", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5230) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-002", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5230) });

            migrationBuilder.InsertData(
                table: "GiftCardCoupons",
                columns: new[] { "Id", "Code", "Created", "GiftCardId", "IsUsed", "OrderId" },
                values: new object[,]
                {
                    { 16, "FANTAS05-003", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5240), 5, false, null },
                    { 17, "FANTAS05-004", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5240), 5, false, null }
                });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 463, DateTimeKind.Local).AddTicks(1530), new DateTime(2026, 1, 6, 20, 31, 55, 462, DateTimeKind.Utc), new DateTime(2026, 3, 7, 20, 31, 55, 462, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 463, DateTimeKind.Local).AddTicks(2370), new DateTime(2025, 12, 18, 20, 31, 55, 462, DateTimeKind.Utc), new DateTime(2026, 2, 13, 20, 31, 55, 462, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 463, DateTimeKind.Local).AddTicks(2400), new DateTime(2025, 12, 23, 20, 31, 55, 462, DateTimeKind.Utc), new DateTime(2026, 2, 25, 20, 31, 55, 462, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 463, DateTimeKind.Local).AddTicks(2420), new DateTime(2026, 1, 3, 20, 31, 55, 462, DateTimeKind.Utc), new DateTime(2026, 6, 2, 20, 31, 55, 462, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 463, DateTimeKind.Local).AddTicks(2440), new DateTime(2025, 12, 27, 20, 31, 55, 462, DateTimeKind.Utc), new DateTime(2026, 3, 20, 20, 31, 55, 462, DateTimeKind.Utc) });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(830));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1210));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1230));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1260));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1270));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1280));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1280));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1290));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1300));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1300));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1310));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1320));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1340));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1350));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1350));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1360));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1370));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 459, DateTimeKind.Local).AddTicks(1380));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 457, DateTimeKind.Local).AddTicks(8580));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local).AddTicks(20));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local).AddTicks(30));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local).AddTicks(40));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local).AddTicks(50));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local).AddTicks(60));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local).AddTicks(70));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local).AddTicks(80));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 458, DateTimeKind.Local).AddTicks(80));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 454, DateTimeKind.Local).AddTicks(7960), "Roob LLC" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 454, DateTimeKind.Local).AddTicks(8830), "Bahringer and Sons" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 454, DateTimeKind.Local).AddTicks(8950), "Boyle LLC" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 454, DateTimeKind.Local).AddTicks(9100), "Barrows - Daugherty" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 454, DateTimeKind.Local).AddTicks(9150), "Ferry Group" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(5800));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6260));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6300));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6320));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6340));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6360));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6380));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6400));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6420));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6440));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6460));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6530));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6550));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6570));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6590));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6610));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6630));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 460, DateTimeKind.Local).AddTicks(6650));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(2660), "Johanna_Mitchell@gmail.com", 1, "Ephraim85" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5390), "Coleman30@hotmail.com", 0, "Angus_Ward45" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5490), "Audreanne.Nicolas30@hotmail.com", 0, "Sarai42" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5580), "Bert57@hotmail.com", "Gregorio6" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5680), "Euna61@gmail.com", "Jayme_Gleason64" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5740), "Sebastian.Quitzon@hotmail.com", "Devan45" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5810), "Tyrell_Mohr@hotmail.com", "Dane1" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5890), "Royce64@yahoo.com", "Frida_Haley" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5960), "Keith51@hotmail.com", 0, "Trystan_Huels" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(6040), "Werner.Casper@hotmail.com", 0, "Alvena.Johnston3" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9910), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9910), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9910), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9910), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9940), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9940), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9940), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9940), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9940), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9990), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9990) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9990), 1 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(7490));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8110));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8130));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8140));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8150));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8160));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8160));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8170));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8170));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(8180));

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

            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 17);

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5879) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5881) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5885) });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5972) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5974) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(5976) });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6014) });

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
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6148));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6150));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(6152));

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
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(6084), 0, 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(8075), 0, 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(8419), 0, 3 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(8779), 0, 4 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9071), 0, 5 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9203), 0, 6 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9393), 0, 7 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9639), 0, 8 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 20, DateTimeKind.Local).AddTicks(9775), 0, 9 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(34), 0, 10 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(265), 0, 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(547), 0, 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(692), 0, 3 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(903), 0, 4 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(1130), 0, 5 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(1354), 0, 6 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(1566), 0, 7 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(1803), 0, 8 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2018), 0, 9 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2231), 0, 10 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2438), 0, 1 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2662), 0, 2 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(2889), 0, 3 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3084), 0, 4 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3315), 0, 5 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3501), 0, 6 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3656), 0, 7 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(3914), 0, 8 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(4154), 0, 9 });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Created", "EditCount", "EditorId" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 21, DateTimeKind.Local).AddTicks(4400), 0, 10 });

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
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4376));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4387));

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
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-002", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4409), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-003", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4462), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-004", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4471) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-001", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4482), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-002", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4492), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-003", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4502), 4 });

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
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-001", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4520), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-002", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4531) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-003", new DateTime(2025, 12, 31, 12, 16, 57, 40, DateTimeKind.Local).AddTicks(4539) });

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
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 23, DateTimeKind.Local).AddTicks(8413));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3777));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3875));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3898));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3917));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3934));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3951));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3967));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3984));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2025, 12, 31, 12, 16, 57, 24, DateTimeKind.Local).AddTicks(3998));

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(7253), "Osborne_Marks@gmail.com", 1, "Odie_Grady" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(7889), "Dudley5@yahoo.com", "Cristina_Christiansen4" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(8251), "Mattie.Gusikowski@gmail.com", "Audie.Bradtke" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(8381), "Jeromy64@yahoo.com", "Myriam_Jones49" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2025, 12, 31, 12, 16, 57, 9, DateTimeKind.Local).AddTicks(8551), "Reed_Ritchie@yahoo.com", 1, "Hunter.Reilly23" });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 7, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(798), 6 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 5, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(807), 9 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 2, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(813), 4 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 21, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(825), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(826), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2025, 12, 31, 12, 16, 57, 35, DateTimeKind.Local).AddTicks(828) });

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
