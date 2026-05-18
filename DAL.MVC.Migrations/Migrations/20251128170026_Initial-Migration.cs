using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.MVC.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class InitialMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Genres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Publishers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Publishers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    AuthorId = table.Column<int>(type: "INTEGER", nullable: false),
                    PublishedYear = table.Column<int>(type: "INTEGER", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    ISBN = table.Column<string>(type: "TEXT", nullable: true),
                    PublisherId = table.Column<int>(type: "INTEGER", nullable: false),
                    CoverImageUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    EditCount = table.Column<int>(type: "INTEGER", nullable: false),
                    EditorId = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Books_Publishers_PublisherId",
                        column: x => x.PublisherId,
                        principalTable: "Publishers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Books_Users_EditorId",
                        column: x => x.EditorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Wishlists",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Wishlists", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Wishlists_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookGenre",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BookId = table.Column<int>(type: "INTEGER", nullable: false),
                    GenreId = table.Column<int>(type: "INTEGER", nullable: false),
                    IsPrimary = table.Column<bool>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookGenre", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookGenre_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookGenre_Genres_GenreId",
                        column: x => x.GenreId,
                        principalTable: "Genres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookId = table.Column<int>(type: "INTEGER", nullable: false),
                    Score = table.Column<int>(type: "INTEGER", nullable: false),
                    Comment = table.Column<string>(type: "TEXT", nullable: true),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ratings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ratings_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Ratings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrderId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookId = table.Column<int>(type: "INTEGER", nullable: false),
                    Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrderItems_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WishlistItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    WishlistId = table.Column<int>(type: "INTEGER", nullable: false),
                    BookId = table.Column<int>(type: "INTEGER", nullable: false),
                    Created = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WishlistItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WishlistItems_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WishlistItems_Wishlists_WishlistId",
                        column: x => x.WishlistId,
                        principalTable: "Wishlists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "Created", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7460), "Dessie", "Zemlak" },
                    { 2, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7868), "Terrill", "Robel" },
                    { 3, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7912), "Audra", "Schuppe" },
                    { 4, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7940), "Dillon", "Frami" },
                    { 5, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7967), "Marley", "Schamberger" },
                    { 6, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(7993), "Retha", "Blick" },
                    { 7, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(8020), "Jordy", "King" },
                    { 8, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(8045), "Micah", "Schowalter" },
                    { 9, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(8166), "Alanna", "Blick" },
                    { 10, new DateTime(2025, 11, 28, 18, 0, 25, 344, DateTimeKind.Local).AddTicks(8201), "Clarabelle", "Kuphal" }
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Created", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(1958), "Reggae" },
                    { 2, new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(4421), "Hip Hop" },
                    { 3, new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(4526), "Rap" },
                    { 4, new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(4547), "Reggae" },
                    { 5, new DateTime(2025, 11, 28, 18, 0, 25, 341, DateTimeKind.Local).AddTicks(4564), "Rock" }
                });

            migrationBuilder.InsertData(
                table: "Publishers",
                columns: new[] { "Id", "Created", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 28, 18, 0, 25, 348, DateTimeKind.Local).AddTicks(216), "Schaden - Howell" },
                    { 2, new DateTime(2025, 11, 28, 18, 0, 25, 348, DateTimeKind.Local).AddTicks(3435), "Hermann - Nicolas" },
                    { 3, new DateTime(2025, 11, 28, 18, 0, 25, 348, DateTimeKind.Local).AddTicks(4215), "Turcotte, Pollich and Satterfield" },
                    { 4, new DateTime(2025, 11, 28, 18, 0, 25, 348, DateTimeKind.Local).AddTicks(4596), "Kuvalis LLC" },
                    { 5, new DateTime(2025, 11, 28, 18, 0, 25, 349, DateTimeKind.Local).AddTicks(610), "Moore - Beatty" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 28, 18, 0, 25, 336, DateTimeKind.Local).AddTicks(9477), "Margie.Brakus@gmail.com", "Kasandra", "Yundt", "HashedPassword", 1 },
                    { 2, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(3867), "Natasha.Prohaska@yahoo.com", "Jairo", "Hintz", "HashedPassword", 1 },
                    { 3, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4278), "Libby83@yahoo.com", "Gabriel", "Doyle", "HashedPassword", 1 },
                    { 4, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4425), "Kristian42@gmail.com", "Annabell", "Tillman", "HashedPassword", 1 },
                    { 5, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4666), "Trevor55@gmail.com", "Tevin", "Boyer", "HashedPassword", 1 },
                    { 6, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4796), "Cornelius43@gmail.com", "Cora", "Koelpin", "HashedPassword", 0 },
                    { 7, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(4922), "Constance_Brown65@hotmail.com", "Alvina", "Senger", "HashedPassword", 0 },
                    { 8, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(5055), "Newton42@gmail.com", "Jerad", "Okuneva", "HashedPassword", 1 },
                    { 9, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(5208), "Madisen.Okuneva25@gmail.com", "Frederik", "Parker", "HashedPassword", 0 },
                    { 10, new DateTime(2025, 11, 28, 18, 0, 25, 337, DateTimeKind.Local).AddTicks(5332), "Frederick.Oberbrunner@yahoo.com", "Kamille", "Glover", "HashedPassword", 1 }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "CoverImageUrl", "Created", "Description", "EditCount", "EditorId", "ISBN", "Price", "PublishedYear", "PublisherId", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, "https://picsum.photos/640/480/?image=771", new DateTime(2025, 11, 28, 18, 0, 25, 352, DateTimeKind.Local).AddTicks(5868), "Dolorem id quaerat quas incidunt iure numquam voluptatem dolores. Adipisci rerum eos ea aut non ea impedit. Dolorum minus placeat qui dolore nobis non. Atque magnam assumenda alias atque ducimus corrupti. Qui enim veniam quidem exercitationem quis at quia. Facilis et odio dolores doloremque sed quo et non.", 0, 1, "1043080877376", 24.758674814253425m, 2000, 1, 0, "Et quasi est." },
                    { 2, 2, "https://picsum.photos/640/480/?image=191", new DateTime(2025, 11, 28, 18, 0, 25, 352, DateTimeKind.Local).AddTicks(9561), "Quis magnam aut. Perspiciatis animi quasi assumenda voluptatem blanditiis porro. Recusandae omnis enim.", 0, 2, "3212464608198", 8.0096291834533340m, 2012, 2, 0, "Autem est et." },
                    { 3, 3, "https://picsum.photos/640/480/?image=396", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(128), "Molestiae numquam nulla quibusdam esse placeat magnam pariatur. Illo corporis et nesciunt dolorem. Ex ut consequatur laborum blanditiis eos laborum autem omnis et. Saepe cumque ipsum beatae odio nihil earum voluptates. Quia ducimus ipsam voluptas quo. In commodi aperiam molestias enim.", 0, 3, "7004820573402", 38.584823821943630m, 1994, 3, 0, "Pariatur vel minima." },
                    { 4, 4, "https://picsum.photos/640/480/?image=499", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(609), "Eos magnam qui aut et tempora neque eveniet sunt veniam. Omnis aliquam sed saepe. Et cum et dolorem in ea quia doloremque possimus commodi. Explicabo vero illum eveniet dolorem quam fuga ducimus cupiditate amet. Officia laborum aut consequuntur ducimus.", 0, 4, "5068289909440", 10.661912521189970m, 2016, 4, 0, "At unde cum." },
                    { 5, 5, "https://picsum.photos/640/480/?image=157", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(994), "Ad eum vitae. Et tempore consequatur cumque laboriosam. Et illo ad.", 0, 5, "9690572888291", 49.454288964371345m, 2012, 5, 0, "Autem ab perspiciatis." },
                    { 6, 6, "https://picsum.photos/640/480/?image=817", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(1319), "Dicta ipsum fugit. Enim sed in corrupti enim officia repudiandae voluptas reprehenderit quia. Quas dolorem hic perferendis sunt eum voluptatem. Corrupti officiis autem atque nobis delectus.", 0, 6, "3102017597317", 32.791212281580665m, 2023, 1, 0, "In qui tempora." },
                    { 7, 7, "https://picsum.photos/640/480/?image=376", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(1684), "Eveniet similique minima aperiam omnis non. Dolor et aut itaque quisquam saepe occaecati delectus voluptatum officiis. Autem sit quisquam. Voluptas neque nobis dignissimos architecto provident explicabo quas doloribus et. Velit quasi id fugiat consequatur provident aut. Consequatur aut officiis pariatur id.", 0, 7, "2268181979715", 19.282231388745005m, 1997, 2, 0, "Exercitationem voluptatibus aut." },
                    { 8, 8, "https://picsum.photos/640/480/?image=924", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(2129), "Dolor eligendi qui tempora. Et et sunt omnis porro fugit ut enim. Non voluptas aut.", 0, 8, "2316641076266", 19.253551177332905m, 2019, 3, 0, "Eos ea est." },
                    { 9, 9, "https://picsum.photos/640/480/?image=307", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(2516), "Nihil dolor et aliquid fuga nesciunt quae temporibus facere. Ut odit exercitationem occaecati velit est voluptatibus sed natus. Veniam numquam molestiae quia veniam. Voluptates in ex eius mollitia et libero inventore blanditiis aspernatur. Temporibus aut praesentium iure.", 0, 9, "3293133907187", 27.501345326891795m, 2004, 4, 0, "Possimus facere quo." },
                    { 10, 10, "https://picsum.photos/640/480/?image=141", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(3069), "Est et sed quia. Iusto labore veritatis ipsam similique adipisci natus. Accusamus et a. Vel quia sed. Dolores quia dignissimos quam repellendus iure iste.", 0, 10, "2817227977767", 17.008273569870860m, 2022, 5, 0, "Quia magnam aperiam." },
                    { 11, 1, "https://picsum.photos/640/480/?image=13", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(3434), "Deserunt magnam et modi necessitatibus sit. Sequi aut explicabo temporibus eum ab nobis vel. Ducimus rem nemo necessitatibus magni sapiente. Corporis doloremque quas ea. Voluptates eos et et sit. Sapiente repellat animi eveniet eum quasi ut qui fugiat et.", 0, 1, "9964410138269", 47.218542880014770m, 1995, 1, 0, "Officia laudantium culpa." },
                    { 12, 2, "https://picsum.photos/640/480/?image=636", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(3855), "Tempora doloribus vel architecto. Illum officiis omnis rerum ut ut unde consequuntur. Iure beatae debitis a eos quibusdam nulla.", 0, 2, "7416396742135", 22.930477146492575m, 2008, 2, 0, "Adipisci iure omnis." },
                    { 13, 3, "https://picsum.photos/640/480/?image=635", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(4101), "Laudantium totam beatae non. Et in unde sed molestias qui dolores qui. Rem et tempore iure iure eum. Pariatur adipisci earum neque. Ut non praesentium recusandae.", 0, 3, "3225324698512", 47.156556882968420m, 1989, 3, 0, "Non qui unde." },
                    { 14, 4, "https://picsum.photos/640/480/?image=822", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(4437), "Totam neque laboriosam aut aperiam et. Dolores consequatur non sapiente consectetur. Sit dolor officia. Eveniet sit sit dicta et. Iste dolore explicabo voluptatem quaerat totam. Voluptatem ex quis aperiam totam dolorem.", 0, 4, "8457022483045", 44.745061630264430m, 2016, 4, 0, "Rem eligendi necessitatibus." },
                    { 15, 5, "https://picsum.photos/640/480/?image=807", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(4783), "Qui repellendus natus itaque aliquid perferendis. Saepe non id ut inventore porro perferendis cumque. Vel magnam neque vel qui aut nobis pariatur quasi. Et officia ab voluptas amet ut eligendi veritatis iusto.", 0, 5, "1854063224960", 13.268692266786815m, 1988, 5, 0, "Nihil asperiores dolorem." },
                    { 16, 6, "https://picsum.photos/640/480/?image=997", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(5087), "Quisquam aut quo et quos excepturi beatae. Rerum esse commodi commodi et culpa mollitia doloribus quibusdam. Nesciunt velit rem et quam ea odit ipsum possimus. Voluptatum quo ad a neque deleniti. Alias ratione quo et quos provident quas quia.", 0, 6, "8160155804310", 35.768636579517575m, 1996, 1, 0, "Sunt laborum repudiandae." },
                    { 17, 7, "https://picsum.photos/640/480/?image=175", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(5516), "Quia qui ea velit ipsum. Mollitia voluptas vitae sint nam libero ut voluptatum similique. Quas eos deserunt vel. Saepe adipisci sed quo quis autem voluptatem autem tenetur animi. At dolores ratione nihil est in eos ullam.", 0, 7, "9771761411213", 43.762484816258045m, 1988, 2, 0, "Aliquid omnis voluptatem." },
                    { 18, 8, "https://picsum.photos/640/480/?image=164", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(5919), "Quasi minima ab consequuntur voluptatem non vel fugiat sit. Quas aut minima exercitationem qui voluptatem nesciunt eaque dolor. Ut ex sed libero. Esse in asperiores distinctio et possimus vero eaque.", 0, 8, "0276688831261", 45.695622486851915m, 1982, 3, 0, "Voluptatum veniam rerum." },
                    { 19, 9, "https://picsum.photos/640/480/?image=92", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(6275), "Amet error porro. Vel molestiae ut. Qui ipsum totam odit est. Numquam quasi odit. Omnis velit tenetur suscipit molestiae et. Ab unde excepturi quo tenetur suscipit quod pariatur est at.", 0, 9, "4563194016197", 36.042169952319080m, 2019, 4, 0, "Et eaque quia." },
                    { 20, 10, "https://picsum.photos/640/480/?image=907", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(6637), "Pariatur quidem voluptatum quia. Aut reprehenderit rerum et quo. Aliquam officiis numquam porro natus totam ratione quis. Deleniti nemo autem animi consequatur. Laudantium qui repudiandae.", 0, 10, "0411608059350", 12.246883724465465m, 1997, 5, 0, "Quibusdam non et." },
                    { 21, 1, "https://picsum.photos/640/480/?image=792", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(6911), "Ut laudantium porro sed ducimus et perspiciatis nulla debitis enim. Esse similique est voluptas. Iste fugit incidunt non at. Rerum neque quasi porro rerum ratione quos. Sint voluptatibus deserunt pariatur cum natus facere delectus. Doloribus praesentium perferendis nesciunt quia id rerum reiciendis.", 0, 1, "1393786175512", 5.42902599574487015m, 2021, 1, 0, "Ullam sint necessitatibus." },
                    { 22, 2, "https://picsum.photos/640/480/?image=1076", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(7343), "Quisquam quae veniam laborum deserunt quam et facere voluptas. Quod molestiae amet id provident. Natus voluptatem qui fugit non qui ut ipsa velit. Sapiente voluptatibus veritatis distinctio sapiente vel totam inventore quaerat.", 0, 2, "0037369237198", 26.51159213693420m, 2006, 2, 0, "Qui aliquid adipisci." },
                    { 23, 3, "https://picsum.photos/640/480/?image=392", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(7708), "Doloribus beatae labore esse omnis praesentium voluptatem est dolor voluptate. Sapiente magni deleniti totam temporibus et unde temporibus quos voluptatem. Et ut quasi necessitatibus ut quas.", 0, 3, "4805312979084", 14.798862230870345m, 2013, 3, 0, "Similique autem debitis." },
                    { 24, 4, "https://picsum.photos/640/480/?image=916", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(8036), "Aut dolor unde voluptas laudantium distinctio debitis. Qui aut nisi accusamus corrupti possimus velit. Quia consequatur est ut non. Doloribus suscipit ut saepe magni et. Eligendi quam et architecto blanditiis. Quo voluptatem possimus aspernatur et veniam.", 0, 4, "7585146076452", 18.684130210282355m, 2017, 4, 0, "Aspernatur recusandae nulla." },
                    { 25, 5, "https://picsum.photos/640/480/?image=565", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(8485), "Architecto sit possimus omnis odio quibusdam aperiam. Corrupti doloribus similique enim repellat. Voluptatum rerum neque est ea corrupti non repellendus. Vitae earum iure tempora voluptatem sapiente sint. Ut non quia.", 0, 5, "2572133358023", 12.160101962350355m, 1986, 5, 0, "Provident autem non." },
                    { 26, 6, "https://picsum.photos/640/480/?image=722", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(8866), "Alias nostrum dolorum. Est illo similique aut nemo similique aut animi. Officiis voluptatum non dolorem rerum et veritatis fugit. Magnam omnis eaque id.", 0, 6, "8033265419913", 8.0968439756412275m, 2004, 1, 0, "Eum qui harum." },
                    { 27, 7, "https://picsum.photos/640/480/?image=370", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(9145), "Laudantium facilis nobis ut quam maxime. Quia delectus consequatur eaque vero quidem officiis amet et. Non minima non perferendis exercitationem possimus iste. Veritatis eius qui quis fuga neque veniam voluptas deserunt enim. Iure nihil tenetur perspiciatis. Quaerat deleniti enim aut quasi totam autem aut ad itaque.", 0, 7, "0674181935200", 34.101215612190410m, 1977, 2, 0, "Est quos doloremque." },
                    { 28, 8, "https://picsum.photos/640/480/?image=170", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(9581), "Magni reiciendis id. Possimus vel dignissimos tempore non. Molestiae nihil perferendis est veritatis mollitia consequuntur. Aut voluptas quaerat cupiditate. Sit nobis modi eos nam consequuntur illo. Consectetur voluptates neque aut quia hic.", 0, 8, "3634497040651", 45.029076237710690m, 1995, 3, 0, "Possimus sit ipsa." },
                    { 29, 9, "https://picsum.photos/640/480/?image=57", new DateTime(2025, 11, 28, 18, 0, 25, 353, DateTimeKind.Local).AddTicks(9950), "Quisquam rerum provident cum dolor unde. Ipsum labore autem pariatur aut itaque est quod quos placeat. Et omnis eum et amet velit atque beatae delectus neque. Est enim nemo velit quod incidunt placeat. Cum nam et explicabo.", 0, 9, "5871765137707", 29.951923403400890m, 1983, 4, 0, "Aut et rerum." },
                    { 30, 10, "https://picsum.photos/640/480/?image=43", new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(327), "Quo et unde occaecati perspiciatis nobis velit. Doloribus aliquid architecto numquam eveniet praesentium. Veritatis deleniti voluptatem quo. Praesentium perferendis sequi earum sint aliquam. Amet et exercitationem aut.", 0, 10, "4933931604015", 35.386979987559380m, 2016, 5, 0, "Quibusdam qui suscipit." }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "Created", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 28, 18, 0, 25, 360, DateTimeKind.Local).AddTicks(1269), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 23.3303066870804520m, 1 },
                    { 2, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(151), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 161.523206113615660m, 6 },
                    { 3, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(315), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 149.864818463039010m, 2 },
                    { 4, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(349), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 53.752007239382790m, 6 },
                    { 5, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(375), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 13.9540681307921590m, 3 },
                    { 6, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(401), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 47.067302901794770m, 8 },
                    { 7, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(426), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 78.184362122874950m, 9 },
                    { 8, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(451), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 78.163453204633480m, 6 },
                    { 9, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(475), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 127.904181297823940m, 6 },
                    { 10, new DateTime(2025, 11, 28, 18, 0, 25, 361, DateTimeKind.Local).AddTicks(500), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 85.287701536569530m, 8 }
                });

            migrationBuilder.InsertData(
                table: "Wishlists",
                columns: new[] { "Id", "Created", "Name", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 28, 18, 0, 25, 384, DateTimeKind.Local).AddTicks(6526), "quasi Collection", 1 },
                    { 2, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(663), "excepturi Collection", 8 },
                    { 3, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(845), "dolorem Collection", 8 },
                    { 4, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(891), "id Collection", 2 },
                    { 5, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(925), "quas Collection", 3 },
                    { 6, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(960), "iure Collection", 3 },
                    { 7, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(995), "voluptatem Collection", 3 },
                    { 8, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(1027), "quod Collection", 2 },
                    { 9, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(1059), "rerum Collection", 2 },
                    { 10, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(1090), "ea Collection", 9 }
                });

            migrationBuilder.InsertData(
                table: "BookGenre",
                columns: new[] { "Id", "BookId", "Created", "GenreId", "IsPrimary" },
                values: new object[,]
                {
                    { 1, 11, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(3039), 1, true },
                    { 2, 11, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(3184), 2, false },
                    { 3, 11, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4580), 3, false },
                    { 4, 15, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4777), 1, true },
                    { 5, 15, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4786), 2, false },
                    { 6, 15, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4805), 3, false },
                    { 7, 26, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4842), 1, true },
                    { 8, 26, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4849), 2, false },
                    { 9, 26, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4855), 3, false },
                    { 10, 4, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4891), 1, true },
                    { 11, 4, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4899), 2, false },
                    { 12, 8, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4928), 1, true },
                    { 13, 14, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4962), 1, true },
                    { 14, 14, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4969), 2, false },
                    { 15, 19, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(4999), 1, true },
                    { 16, 19, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5007), 2, false },
                    { 17, 19, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5013), 3, false },
                    { 18, 22, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5046), 1, true },
                    { 19, 22, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5053), 2, false },
                    { 20, 13, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5085), 1, true },
                    { 21, 13, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5092), 2, false },
                    { 22, 13, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5098), 3, false },
                    { 23, 2, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5126), 1, true },
                    { 24, 17, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5156), 1, true },
                    { 25, 7, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5186), 1, true },
                    { 26, 7, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5193), 2, false },
                    { 27, 12, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5221), 1, true },
                    { 28, 12, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5228), 2, false },
                    { 29, 21, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5431), 1, true },
                    { 30, 21, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5440), 2, false },
                    { 31, 29, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5472), 1, true },
                    { 32, 29, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5479), 2, false },
                    { 33, 29, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5485), 3, false },
                    { 34, 16, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5518), 1, true },
                    { 35, 25, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5547), 1, true },
                    { 36, 25, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5554), 2, false },
                    { 37, 25, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5561), 3, false },
                    { 38, 6, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5592), 1, true },
                    { 39, 6, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5599), 2, false },
                    { 40, 6, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5605), 3, false },
                    { 41, 18, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5635), 1, true },
                    { 42, 18, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5642), 2, false },
                    { 43, 18, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5649), 3, false },
                    { 44, 10, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5677), 1, true },
                    { 45, 24, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5706), 1, true },
                    { 46, 24, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5713), 2, false },
                    { 47, 24, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5719), 3, false },
                    { 48, 23, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5748), 1, true },
                    { 49, 23, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5755), 2, false },
                    { 50, 23, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5761), 3, false },
                    { 51, 5, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5790), 1, true },
                    { 52, 5, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5797), 2, false },
                    { 53, 5, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5803), 3, false },
                    { 54, 20, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5831), 1, true },
                    { 55, 3, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5860), 1, true },
                    { 56, 3, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5867), 2, false },
                    { 57, 3, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5873), 3, false },
                    { 58, 28, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5974), 1, true },
                    { 59, 28, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(5982), 2, false },
                    { 60, 30, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6011), 1, true },
                    { 61, 30, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6019), 2, false },
                    { 62, 30, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6026), 3, false },
                    { 63, 9, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6056), 1, true },
                    { 64, 9, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6063), 2, false },
                    { 65, 9, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6069), 3, false },
                    { 66, 27, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6102), 1, true },
                    { 67, 27, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6109), 2, false },
                    { 68, 1, new DateTime(2025, 11, 28, 18, 0, 25, 354, DateTimeKind.Local).AddTicks(6139), 1, true }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "BookId", "Created", "OrderId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 3, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(193), 1, 3, 17.778481718980925m },
                    { 2, 25, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(2909), 8, 1, 23.403265587241975m },
                    { 3, 16, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3016), 3, 1, 14.678511081579375m },
                    { 4, 1, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3047), 3, 1, 23.520793339014425m },
                    { 5, 27, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3068), 2, 3, 13.971626595115125m },
                    { 6, 16, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3089), 2, 2, 22.687637029535900m },
                    { 7, 19, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3109), 6, 3, 23.697068499725800m },
                    { 8, 8, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3130), 4, 3, 10.263654843561200m },
                    { 9, 15, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3151), 6, 1, 24.269471228713850m },
                    { 10, 15, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3237), 1, 2, 17.161510664579225m },
                    { 11, 14, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3261), 8, 1, 12.076012847049175m },
                    { 12, 9, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3281), 7, 2, 26.317016913703175m },
                    { 13, 26, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3322), 2, 2, 20.395835363490425m },
                    { 14, 15, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3344), 5, 1, 18.429097080803050m },
                    { 15, 3, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3364), 8, 3, 9.423555896814700m },
                    { 16, 13, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3384), 1, 2, 5.3739781213803125m },
                    { 17, 1, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3404), 9, 3, 23.264741249505775m },
                    { 18, 11, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3424), 8, 3, 22.77947384062200m },
                    { 19, 12, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3445), 5, 2, 21.311363359592550m },
                    { 20, 3, new DateTime(2025, 11, 28, 18, 0, 25, 379, DateTimeKind.Local).AddTicks(3465), 3, 1, 12.142404644816375m }
                });

            migrationBuilder.InsertData(
                table: "Ratings",
                columns: new[] { "Id", "BookId", "Comment", "Created", "Score", "UserId" },
                values: new object[,]
                {
                    { 1, 3, "Excepturi quibusdam dolorem dolorem id quaerat.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(6540), 4, 1 },
                    { 2, 7, "Numquam voluptatem dolores quod adipisci rerum.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(8788), 2, 6 },
                    { 3, 11, "Non ea impedit culpa dolorum minus.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9016), 1, 9 },
                    { 4, 12, "Nobis non sint atque magnam assumenda.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9097), 2, 8 },
                    { 5, 15, "Corrupti quo qui enim veniam quidem.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9162), 3, 1 },
                    { 6, 12, "Quia at facilis et odio dolores.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9220), 5, 3 },
                    { 7, 17, "Et non dolor explicabo quam laboriosam.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9281), 4, 1 },
                    { 8, 25, "Accusamus qui assumenda commodi id quo.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9345), 1, 1 },
                    { 9, 12, "Et quaerat architecto quasi quis magnam.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9405), 4, 5 },
                    { 10, 18, "Animi quasi assumenda voluptatem blanditiis porro.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9460), 3, 9 },
                    { 11, 29, "Enim reprehenderit exercitationem aut aliquam laudantium.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9519), 3, 1 },
                    { 12, 13, "Dicta vel fugit recusandae dolor et.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9589), 4, 7 },
                    { 13, 12, "Quidem asperiores facilis molestiae numquam nulla.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9646), 2, 9 },
                    { 14, 13, "Magnam pariatur ad illo corporis et.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9703), 4, 8 },
                    { 15, 6, "Ex ut consequatur laborum blanditiis eos.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9760), 5, 2 },
                    { 16, 24, "Et libero saepe cumque ipsum beatae.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9818), 4, 7 },
                    { 17, 13, "Voluptates nisi quia ducimus ipsam voluptas.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9880), 5, 5 },
                    { 18, 11, "Commodi aperiam molestias enim omnis aut.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9938), 3, 8 },
                    { 19, 15, "Enim voluptatem ut repellendus ipsam quam.", new DateTime(2025, 11, 28, 18, 0, 25, 381, DateTimeKind.Local).AddTicks(9994), 5, 1 },
                    { 20, 11, "At unde cum velit laborum aut.", new DateTime(2025, 11, 28, 18, 0, 25, 382, DateTimeKind.Local).AddTicks(60), 4, 1 }
                });

            migrationBuilder.InsertData(
                table: "WishlistItems",
                columns: new[] { "Id", "BookId", "Created", "WishlistId" },
                values: new object[,]
                {
                    { 1, 7, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4452), 7 },
                    { 2, 10, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4489), 10 },
                    { 3, 21, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4494), 10 },
                    { 4, 10, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4499), 2 },
                    { 5, 11, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4503), 4 },
                    { 6, 21, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4508), 6 },
                    { 7, 22, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4513), 8 },
                    { 8, 2, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4518), 4 },
                    { 9, 27, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4523), 6 },
                    { 10, 25, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4528), 4 },
                    { 11, 12, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4532), 6 },
                    { 12, 19, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4538), 8 },
                    { 13, 24, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4542), 7 },
                    { 14, 22, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4547), 9 },
                    { 15, 13, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4551), 8 },
                    { 16, 13, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4556), 6 },
                    { 17, 3, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4560), 9 },
                    { 18, 22, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4565), 3 },
                    { 19, 28, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4570), 5 },
                    { 20, 17, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4574), 5 },
                    { 21, 4, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4579), 1 },
                    { 22, 29, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4585), 4 },
                    { 23, 10, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4589), 3 },
                    { 24, 3, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4595), 3 },
                    { 25, 30, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4599), 1 },
                    { 26, 21, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4625), 8 },
                    { 27, 5, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4631), 5 },
                    { 28, 9, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4635), 8 },
                    { 29, 21, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4640), 7 },
                    { 30, 15, new DateTime(2025, 11, 28, 18, 0, 25, 385, DateTimeKind.Local).AddTicks(4645), 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookGenre_BookId",
                table: "BookGenre",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_BookGenre_GenreId",
                table: "BookGenre",
                column: "GenreId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_EditorId",
                table: "Books",
                column: "EditorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_PublisherId",
                table: "Books",
                column: "PublisherId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_BookId",
                table: "OrderItems",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItems",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_BookId",
                table: "Ratings",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Ratings_UserId",
                table: "Ratings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_WishlistItems_BookId",
                table: "WishlistItems",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_WishlistItems_WishlistId",
                table: "WishlistItems",
                column: "WishlistId");

            migrationBuilder.CreateIndex(
                name: "IX_Wishlists_UserId",
                table: "Wishlists",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookGenre");

            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "WishlistItems");

            migrationBuilder.DropTable(
                name: "Genres");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Wishlists");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Publishers");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
