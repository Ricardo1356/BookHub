using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.API.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class AuditUpdatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "UpdatedAt",
                table: "AuditBooks",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2220), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2220) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2230), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2230) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2230), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2230) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2240), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2230) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2240), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2240) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2240), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2240) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2240), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2240) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2250) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2260) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2270) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2280) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2290), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2290) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2290), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2290) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2290), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2290) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2290), new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2290) });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(340), "Megane", "Rodriguez" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(580), "Tiara", "Kutch" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(590), "Alisha", "O'Conner" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(620), "Archibald", "Swift" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(640), "Frieda", "Legros" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(660), "Keith", "Nolan" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(670), "Raymundo", "Bogan" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(690), "Isac", "Stoltenberg" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(700), "Marietta", "Wehner" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 246, DateTimeKind.Local).AddTicks(720), "Cody", "Hermiston" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1880));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1890));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1890));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1900) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1900) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1900) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1910) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1910) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1910) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1920) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1920) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1930) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1940) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1940) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1950) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1950) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1950) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1960) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1960) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1970) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1970) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1970) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1980) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1980) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1990) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(1990) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2000) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2000) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2010) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2010) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2020) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2020) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2020) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2030) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2040) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2040) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2040) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2050) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2050) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2050) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2080) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2090) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2090) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2090) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2100) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2100) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2100) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2110) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2110) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2110) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2120) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2130));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2130));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2130));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2140) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2140) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2140) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2150) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2150) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2150) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2150) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2160) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2160) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2160) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(2180) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(5100));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(6810));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(6960));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(7150));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(7320));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(7470));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(7570));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(7730));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(7820));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(7960));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(8050));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(8200));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(8290));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(8410));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(8520));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(8620));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(8760));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(8890));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9000));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9110));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9210));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9350));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9460));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9560));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9690));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9800));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 249, DateTimeKind.Local).AddTicks(9900));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(40));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(170));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 250, DateTimeKind.Local).AddTicks(280));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 244, DateTimeKind.Local).AddTicks(5320), "Classical" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 244, DateTimeKind.Local).AddTicks(5950), "Soul" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 244, DateTimeKind.Local).AddTicks(5970), "Stage And Screen" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 244, DateTimeKind.Local).AddTicks(5980), "Reggae" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 244, DateTimeKind.Local).AddTicks(5990), "Jazz" });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(460));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(530));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-003", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(540), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-004", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(540), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-001", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(550) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-002", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(550) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-003", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(550) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-004", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(560), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-001", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(560) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-002", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(570) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-003", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(570) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(580));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(580));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-003", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(590), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-004", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(590), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-005", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(610), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-001", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(610) });

            migrationBuilder.InsertData(
                table: "GiftCardCoupons",
                columns: new[] { "Id", "Code", "Created", "GiftCardId", "IsUsed", "OrderId" },
                values: new object[,]
                {
                    { 18, "FANTAS05-002", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(620), 5, false, null },
                    { 19, "FANTAS05-003", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(620), 5, false, null },
                    { 20, "FANTAS05-004", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(630), 5, false, null },
                    { 21, "FANTAS05-005", new DateTime(2026, 1, 11, 22, 14, 12, 261, DateTimeKind.Local).AddTicks(630), 5, false, null }
                });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 259, DateTimeKind.Local).AddTicks(2660), new DateTime(2026, 1, 6, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390), new DateTime(2026, 3, 7, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 259, DateTimeKind.Local).AddTicks(4750), new DateTime(2025, 12, 18, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390), new DateTime(2026, 2, 13, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 259, DateTimeKind.Local).AddTicks(4800), new DateTime(2025, 12, 23, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390), new DateTime(2026, 2, 25, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 259, DateTimeKind.Local).AddTicks(4830), new DateTime(2026, 1, 3, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390), new DateTime(2026, 6, 2, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 259, DateTimeKind.Local).AddTicks(4850), new DateTime(2025, 12, 27, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390), new DateTime(2026, 3, 20, 21, 14, 12, 257, DateTimeKind.Utc).AddTicks(3390) });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 253, DateTimeKind.Local).AddTicks(9590));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(650));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(680));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(690));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(690));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(700));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(710));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(720));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(730));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(730));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(740));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(750));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(760));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(760));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(770));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(780));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(790));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(790));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(800));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 254, DateTimeKind.Local).AddTicks(810));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(2050));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4610));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4640));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4650));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4660));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4670));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4680));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4690));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4700));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 252, DateTimeKind.Local).AddTicks(4710));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 247, DateTimeKind.Local).AddTicks(5470), "Mann - Hansen" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 247, DateTimeKind.Local).AddTicks(7520), "Sawayn, Auer and Harber" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 247, DateTimeKind.Local).AddTicks(7710), "Reilly Group" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 248, DateTimeKind.Local).AddTicks(270), "Hintz - Franecki" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 248, DateTimeKind.Local).AddTicks(360), "Okuneva, Rowe and Bradtke" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(4070));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5090));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5160));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5190));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5210));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5240));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5270));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5290));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5320));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5360));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5380));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5400));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5430));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5450));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5460));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5490));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5510));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5540));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5560));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 255, DateTimeKind.Local).AddTicks(5570));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 242, DateTimeKind.Local).AddTicks(8560), "Juanita_Wolff@gmail.com", "Melisa20" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(280), "Tyree28@gmail.com", "Helene_Goyette" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(380), "Janick_Ritchie42@hotmail.com", 1, "Tevin99" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(480), "Theodore_Bartell2@gmail.com", "Kailyn_Lowe" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(570), "Shirley_Hermiston90@gmail.com", "Breanne31" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(660), "Robbie.Wintheiser59@hotmail.com", 0, "Lester_Emmerich39" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(730), "Christopher_Feest@hotmail.com", 1, "Reynold32" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(850), "Verna.Zemlak@yahoo.com", 1, "Brooks.Bergnaum91" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(900), "Toy.Hermiston48@hotmail.com", "Tom0" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 14, 12, 243, DateTimeKind.Local).AddTicks(950), "Blanca66@yahoo.com", 1, "Carleton_Labadie78" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3350), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3350), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3350), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3350), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3350), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3360), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3360), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3360), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3360), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3360), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3360) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3360), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3360), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3370) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3370), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3370), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3370) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3370), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3370), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3370), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3370), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3380), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3380), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3380), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3380), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3380), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3380), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3380), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3380), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(3390), 7 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 256, DateTimeKind.Local).AddTicks(9950));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1290));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1320));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1330));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1340));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1350));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1360));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1360));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1370));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 14, 12, 257, DateTimeKind.Local).AddTicks(1380));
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

            migrationBuilder.DropColumn(
                name: "UpdatedAt",
                table: "AuditBooks");

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6480));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6490));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6500));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6510));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6520));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6530));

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
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6150));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6150));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6150));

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6350) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6350) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6350) });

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
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6380));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6380));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 456, DateTimeKind.Local).AddTicks(6380));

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
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-001", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5170), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-002", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5180), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-003", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5180) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-004", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5190) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-005", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5190) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-001", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5200), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-002", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5200) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-003", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5210) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-004", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5210) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5220));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-001", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5230), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-002", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5230), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "FANTAS05-003", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5240), 5 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-004", new DateTime(2026, 1, 11, 21, 31, 55, 464, DateTimeKind.Local).AddTicks(5240) });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(2660), "Johanna_Mitchell@gmail.com", "Ephraim85" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5390), "Coleman30@hotmail.com", "Angus_Ward45" });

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
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5740), "Sebastian.Quitzon@hotmail.com", 1, "Devan45" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5810), "Tyrell_Mohr@hotmail.com", 0, "Dane1" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5890), "Royce64@yahoo.com", 0, "Frida_Haley" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 31, 55, 450, DateTimeKind.Local).AddTicks(5960), "Keith51@hotmail.com", "Trystan_Huels" });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9920) });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930) });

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
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9930) });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 21, 31, 55, 461, DateTimeKind.Local).AddTicks(9990), 6 });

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
        }
    }
}
