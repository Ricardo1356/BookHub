using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.MVC.Migrations.Migrations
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
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7550), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7550) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7560), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7560) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7560), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7560) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7560) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7570) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7580) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7590) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7600) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7610) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7620), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7620) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7620), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7620) });

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "Created", "UpdatedAt" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7620), new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7620) });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1540), "Alisa", "Conn" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1700), "Sincere", "Ziemann" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1720), "Amya", "Kuhic" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1740), "Reuben", "Klocko" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1760), "Jazmin", "Runolfsdottir" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1810), "Janelle", "Herman" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1820), "Braxton", "Trantow" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1830), "Ivory", "Kozey" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1860), "River", "Emmerich" });

            migrationBuilder.UpdateData(
                table: "Authors",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "FirstName", "LastName" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 250, DateTimeKind.Local).AddTicks(1870), "Lurline", "Douglas" });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7240));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7240));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7240));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7250) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7260) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 5, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7260) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7270) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7270) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7270) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7280) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7280) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7290) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7290));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7290));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7300) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7300) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 17, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7300) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7310) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7310) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7320) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7320) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7320) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7330) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7330) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7340) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7340) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7350) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 28, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7350) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 3, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7360) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 31,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 32,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 33,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7370) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 34,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 13, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7380) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 35,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7380) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 36,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 37,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 38,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 39,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7390) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 40,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 41,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 42,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 43,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7400) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 44,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 2, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7410) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 45,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 46,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 47,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 16, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7420) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 48,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 49,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 50,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7430) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 51,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 52,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7440) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 54,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7450) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 55,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7470) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 56,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7470) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 57,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 12, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7470) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 58,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7480) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 59,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7480) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 60,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7490) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 61,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7490) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 62,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 7, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7490) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 63,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7500) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 64,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7500) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 65,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7500) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 66,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7510) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 67,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7510) });

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 68,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(7510) });

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(1570));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(2600));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(2720));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(2900));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3040));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3110));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3220));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3360));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3440));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3560));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3650));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3790));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3870));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(3960));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4080));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4190));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4320));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4430));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4520));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4650));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4740));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4880));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(4980));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(5070));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(5200));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(5300));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(5390));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(5560));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(5670));

            migrationBuilder.UpdateData(
                table: "Books",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 253, DateTimeKind.Local).AddTicks(5790));

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 248, DateTimeKind.Local).AddTicks(7240), "Metal" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 248, DateTimeKind.Local).AddTicks(7950), "Classical" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 248, DateTimeKind.Local).AddTicks(7970), "Blues" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 248, DateTimeKind.Local).AddTicks(7980), "Metal" });

            migrationBuilder.UpdateData(
                table: "Genres",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 248, DateTimeKind.Local).AddTicks(7990), "Stage And Screen" });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9120));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9200));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-001", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9210), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-002", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9210), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-003", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9220), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-004", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9220) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-005", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9230) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-001", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9230), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-002", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9230), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "RUSTIC03-003", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9240), 3 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-004", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9240) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-005", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9250) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9250));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9260));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9260));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-004", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9270), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "AWESOM04-005", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9270), 4 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-001", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9270) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "Code", "Created" },
                values: new object[] { "FANTAS05-002", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9280) });

            migrationBuilder.InsertData(
                table: "GiftCardCoupons",
                columns: new[] { "Id", "Code", "Created", "GiftCardId", "IsUsed", "OrderId" },
                values: new object[,]
                {
                    { 20, "FANTAS05-003", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9300), 5, false, null },
                    { 21, "FANTAS05-004", new DateTime(2026, 1, 11, 22, 15, 50, 262, DateTimeKind.Local).AddTicks(9310), 5, false, null }
                });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 261, DateTimeKind.Local).AddTicks(5800), new DateTime(2026, 1, 6, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070), new DateTime(2026, 3, 7, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 261, DateTimeKind.Local).AddTicks(7130), new DateTime(2025, 12, 18, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070), new DateTime(2026, 2, 13, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 261, DateTimeKind.Local).AddTicks(7170), new DateTime(2025, 12, 23, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070), new DateTime(2026, 2, 25, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 261, DateTimeKind.Local).AddTicks(7190), new DateTime(2026, 1, 3, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070), new DateTime(2026, 6, 2, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "GiftCards",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 261, DateTimeKind.Local).AddTicks(7210), new DateTime(2025, 12, 27, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070), new DateTime(2026, 3, 20, 21, 15, 50, 260, DateTimeKind.Utc).AddTicks(2070) });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(4620));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6240));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6270));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6280));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6280));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6290));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6300));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6310));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6320));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6320));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6330));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6340));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6350));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6360));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6360));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6370));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6380));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6390));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6390));

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 256, DateTimeKind.Local).AddTicks(6400));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(8340));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9760));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9790));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9800));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9810));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9820));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9830));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9840));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9840));

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 254, DateTimeKind.Local).AddTicks(9850));

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 251, DateTimeKind.Local).AddTicks(8060), "Hirthe - Armstrong" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 251, DateTimeKind.Local).AddTicks(9420), "Kovacek - Hamill" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 251, DateTimeKind.Local).AddTicks(9530), "Schneider and Sons" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 251, DateTimeKind.Local).AddTicks(9640), "King LLC" });

            migrationBuilder.UpdateData(
                table: "Publishers",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Name" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 251, DateTimeKind.Local).AddTicks(9720), "Sawayn - Schmeler" });

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(1440));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2390));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2450));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2480));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2500));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2570));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2590));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2620));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2680));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2700));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2750));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2780));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2800));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2820));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2850));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2870));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2890));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2910));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2940));

            migrationBuilder.UpdateData(
                table: "Ratings",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 258, DateTimeKind.Local).AddTicks(2960));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(1300), "Shane_Thiel37@yahoo.com", "Marlon.Macejkovic19" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(3890), "Elmira7@yahoo.com", "Roma53" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(4030), "Braulio53@hotmail.com", 1, "Lizzie_Hammes" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(4120), "Ethelyn42@hotmail.com", 0, "Florian91" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(4200), "Kariane34@hotmail.com", "Jody54" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(4300), "Darion.Howe@yahoo.com", "Cassandra_Friesen73" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(4380), "Makenna9@hotmail.com", "Maya24" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(4520), "Jan93@yahoo.com", 1, "Hadley_Paucek50" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(4590), "Amara_Sporer@gmail.com", 0, "Ellen34" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 247, DateTimeKind.Local).AddTicks(4690), "Camylle48@hotmail.com", "Vida31" });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 18, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2030), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2040), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 8, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2040), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 20, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2040), 2 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2040), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2040), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 9, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2040), 1 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 1, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2040), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2040), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2050), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 19, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2050), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2050), 8 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 26, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2050) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 14,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 11, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2050), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 15,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 15, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2050), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 16,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2050), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 27, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2050) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2060), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2060) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 20,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2060), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 21,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 24, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2060), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 22,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 22, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2060), 6 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 23,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 29, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2060), 10 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 24,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2060), 9 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 25,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 14, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2060), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 26,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 4, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2070), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 27,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 6, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2070), 3 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 28,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2070), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 29,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2070), 7 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 30,
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 10, new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(2070), 4 });

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 1,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 259, DateTimeKind.Local).AddTicks(8520));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 259, DateTimeKind.Local).AddTicks(9940));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 259, DateTimeKind.Local).AddTicks(9960));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 259, DateTimeKind.Local).AddTicks(9970));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 259, DateTimeKind.Local).AddTicks(9990));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(10));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(10));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(20));

            migrationBuilder.UpdateData(
                table: "Wishlists",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 22, 15, 50, 260, DateTimeKind.Local).AddTicks(30));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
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
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8900));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8910));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8920));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 4,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8920));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 5,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8930));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 6,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8930));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 7,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8930));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 8,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 9,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 10,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 11,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 12,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8940));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 16,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 17,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 18,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8960));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 19,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 20,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 21,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 22,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 23,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 24,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 25,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 26,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8970));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 27,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8980));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 28,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8980));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 29,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8980));

            migrationBuilder.UpdateData(
                table: "AuditBooks",
                keyColumn: "Id",
                keyValue: 30,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8980));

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
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8570));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 2,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8580));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 3,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8580));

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
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8630));

            migrationBuilder.UpdateData(
                table: "BookGenre",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 819, DateTimeKind.Local).AddTicks(8630));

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
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-003", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5430), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-004", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5440), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "ERGONO01-005", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5440), 1 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-001", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5450) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "Code", "Created" },
                values: new object[] { "HANDMA02-002", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5450) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-003", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5460), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-004", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5460), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "Code", "Created", "GiftCardId" },
                values: new object[] { "HANDMA02-005", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5470), 2 });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-001", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5480) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "Code", "Created" },
                values: new object[] { "RUSTIC03-002", new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5480) });

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 13,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5490));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 14,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5490));

            migrationBuilder.UpdateData(
                table: "GiftCardCoupons",
                keyColumn: "Id",
                keyValue: 15,
                column: "Created",
                value: new DateTime(2026, 1, 11, 21, 37, 20, 828, DateTimeKind.Local).AddTicks(5500));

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 813, DateTimeKind.Local).AddTicks(8680), "Edward.Treutel56@hotmail.com", "Shany64" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(620), "Hester_Kerluke@hotmail.com", "Nash.Collins" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Created", "Email", "Role", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(700), "Justyn36@yahoo.com", 0, "Lorenz.Stanton79" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(1000), "Kenny_Erdman@hotmail.com", "Lia_Cruickshank" });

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
                columns: new[] { "Created", "Email", "Username" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 814, DateTimeKind.Local).AddTicks(1200), "Trace39@hotmail.com", "Rosa92" });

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
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 4 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 13,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520) });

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
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 17,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 21, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7520) });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 18,
                columns: new[] { "Created", "WishlistId" },
                values: new object[] { new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 5 });

            migrationBuilder.UpdateData(
                table: "WishlistItems",
                keyColumn: "Id",
                keyValue: 19,
                columns: new[] { "BookId", "Created" },
                values: new object[] { 30, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530) });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 25, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7530), 1 });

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
                columns: new[] { "BookId", "Created", "WishlistId" },
                values: new object[] { 23, new DateTime(2026, 1, 11, 21, 37, 20, 825, DateTimeKind.Local).AddTicks(7540), 6 });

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
        }
    }
}
