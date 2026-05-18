using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.API.Migrations.Migrations
{
    /// <inheritdoc />
    public partial class Initial_Migration : Migration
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
                    { 1, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9260), "Enola", "Mueller" },
                    { 2, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9678), "Ernest", "West" },
                    { 3, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9725), "Bo", "Stanton" },
                    { 4, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9757), "Sophia", "Weber" },
                    { 5, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9785), "Sam", "Ortiz" },
                    { 6, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9811), "Jena", "Lesch" },
                    { 7, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9838), "Eloise", "Cassin" },
                    { 8, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9865), "Myrtie", "Kunde" },
                    { 9, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9892), "Noel", "Welch" },
                    { 10, new DateTime(2025, 11, 27, 18, 34, 38, 5, DateTimeKind.Local).AddTicks(9917), "Lera", "Gibson" }
                });

            migrationBuilder.InsertData(
                table: "Genres",
                columns: new[] { "Id", "Created", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 27, 18, 34, 38, 2, DateTimeKind.Local).AddTicks(2212), "Electronic" },
                    { 2, new DateTime(2025, 11, 27, 18, 34, 38, 2, DateTimeKind.Local).AddTicks(4887), "Funk" },
                    { 3, new DateTime(2025, 11, 27, 18, 34, 38, 2, DateTimeKind.Local).AddTicks(4993), "Folk" },
                    { 4, new DateTime(2025, 11, 27, 18, 34, 38, 2, DateTimeKind.Local).AddTicks(5015), "Hip Hop" },
                    { 5, new DateTime(2025, 11, 27, 18, 34, 38, 2, DateTimeKind.Local).AddTicks(5031), "Pop" }
                });

            migrationBuilder.InsertData(
                table: "Publishers",
                columns: new[] { "Id", "Created", "Name" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 27, 18, 34, 38, 9, DateTimeKind.Local).AddTicks(4054), "Zboncak and Sons" },
                    { 2, new DateTime(2025, 11, 27, 18, 34, 38, 9, DateTimeKind.Local).AddTicks(9079), "O'Kon, Armstrong and Wolf" },
                    { 3, new DateTime(2025, 11, 27, 18, 34, 38, 9, DateTimeKind.Local).AddTicks(9896), "Pagac, Hettinger and Hills" },
                    { 4, new DateTime(2025, 11, 27, 18, 34, 38, 10, DateTimeKind.Local).AddTicks(295), "Mann Inc" },
                    { 5, new DateTime(2025, 11, 27, 18, 34, 38, 10, DateTimeKind.Local).AddTicks(563), "Leuschke Inc" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Created", "Email", "FirstName", "LastName", "PasswordHash", "Role" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(3488), "Joan.Kilback0@yahoo.com", "Keely", "Jacobs", "HashedPassword", 1 },
                    { 2, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(7709), "Shawn.VonRueden17@gmail.com", "Marlon", "Hettinger", "HashedPassword", 0 },
                    { 3, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(8101), "Gavin_Stehr38@yahoo.com", "Kaleigh", "Schneider", "HashedPassword", 0 },
                    { 4, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(8258), "Lenore_Moen61@hotmail.com", "Filomena", "Halvorson", "HashedPassword", 1 },
                    { 5, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(8461), "Randall_Hoppe11@gmail.com", "Marilie", "Pouros", "HashedPassword", 0 },
                    { 6, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(8593), "Trinity37@hotmail.com", "Luigi", "Marvin", "HashedPassword", 1 },
                    { 7, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(8718), "Iva_Pouros@yahoo.com", "Henri", "Macejkovic", "HashedPassword", 0 },
                    { 8, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(8828), "Kasandra75@gmail.com", "Mitchel", "Herzog", "HashedPassword", 0 },
                    { 9, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(9057), "Aliya.Romaguera89@yahoo.com", "Timmy", "Ondricka", "HashedPassword", 0 },
                    { 10, new DateTime(2025, 11, 27, 18, 34, 37, 998, DateTimeKind.Local).AddTicks(9188), "Helmer.Kerluke12@yahoo.com", "Rod", "Dibbert", "HashedPassword", 0 }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "CoverImageUrl", "Created", "Description", "EditCount", "EditorId", "ISBN", "Price", "PublishedYear", "PublisherId", "Status", "Title" },
                values: new object[,]
                {
                    { 1, 1, "https://picsum.photos/640/480/?image=771", new DateTime(2025, 11, 27, 18, 34, 38, 13, DateTimeKind.Local).AddTicks(7937), "Dolorem id quaerat quas incidunt iure numquam voluptatem dolores. Adipisci rerum eos ea aut non ea impedit. Dolorum minus placeat qui dolore nobis non. Atque magnam assumenda alias atque ducimus corrupti. Qui enim veniam quidem exercitationem quis at quia. Facilis et odio dolores doloremque sed quo et non.", 0, 1, "1043080877376", 24.758674814253425m, 2000, 1, 0, "Et quasi est." },
                    { 2, 2, "https://picsum.photos/640/480/?image=191", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(1360), "Quis magnam aut. Perspiciatis animi quasi assumenda voluptatem blanditiis porro. Recusandae omnis enim.", 0, 2, "3212464608198", 8.0096291834533340m, 2012, 2, 0, "Autem est et." },
                    { 3, 3, "https://picsum.photos/640/480/?image=396", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(1918), "Molestiae numquam nulla quibusdam esse placeat magnam pariatur. Illo corporis et nesciunt dolorem. Ex ut consequatur laborum blanditiis eos laborum autem omnis et. Saepe cumque ipsum beatae odio nihil earum voluptates. Quia ducimus ipsam voluptas quo. In commodi aperiam molestias enim.", 0, 3, "7004820573402", 38.584823821943630m, 1994, 3, 0, "Pariatur vel minima." },
                    { 4, 4, "https://picsum.photos/640/480/?image=499", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(2458), "Eos magnam qui aut et tempora neque eveniet sunt veniam. Omnis aliquam sed saepe. Et cum et dolorem in ea quia doloremque possimus commodi. Explicabo vero illum eveniet dolorem quam fuga ducimus cupiditate amet. Officia laborum aut consequuntur ducimus.", 0, 4, "5068289909440", 10.661912521189970m, 2016, 4, 0, "At unde cum." },
                    { 5, 5, "https://picsum.photos/640/480/?image=157", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(2908), "Ad eum vitae. Et tempore consequatur cumque laboriosam. Et illo ad.", 0, 5, "9690572888291", 49.454288964371345m, 2012, 5, 0, "Autem ab perspiciatis." },
                    { 6, 6, "https://picsum.photos/640/480/?image=817", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(3174), "Dicta ipsum fugit. Enim sed in corrupti enim officia repudiandae voluptas reprehenderit quia. Quas dolorem hic perferendis sunt eum voluptatem. Corrupti officiis autem atque nobis delectus.", 0, 6, "3102017597317", 32.791212281580665m, 2023, 1, 0, "In qui tempora." },
                    { 7, 7, "https://picsum.photos/640/480/?image=376", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(3473), "Eveniet similique minima aperiam omnis non. Dolor et aut itaque quisquam saepe occaecati delectus voluptatum officiis. Autem sit quisquam. Voluptas neque nobis dignissimos architecto provident explicabo quas doloribus et. Velit quasi id fugiat consequatur provident aut. Consequatur aut officiis pariatur id.", 0, 7, "2268181979715", 19.282231388745005m, 1997, 2, 0, "Exercitationem voluptatibus aut." },
                    { 8, 8, "https://picsum.photos/640/480/?image=924", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(3977), "Dolor eligendi qui tempora. Et et sunt omnis porro fugit ut enim. Non voluptas aut.", 0, 8, "2316641076266", 19.253551177332905m, 2019, 3, 0, "Eos ea est." },
                    { 9, 9, "https://picsum.photos/640/480/?image=307", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(4450), "Nihil dolor et aliquid fuga nesciunt quae temporibus facere. Ut odit exercitationem occaecati velit est voluptatibus sed natus. Veniam numquam molestiae quia veniam. Voluptates in ex eius mollitia et libero inventore blanditiis aspernatur. Temporibus aut praesentium iure.", 0, 9, "3293133907187", 27.501345326891795m, 2004, 4, 0, "Possimus facere quo." },
                    { 10, 10, "https://picsum.photos/640/480/?image=141", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(4883), "Est et sed quia. Iusto labore veritatis ipsam similique adipisci natus. Accusamus et a. Vel quia sed. Dolores quia dignissimos quam repellendus iure iste.", 0, 10, "2817227977767", 17.008273569870860m, 2022, 5, 0, "Quia magnam aperiam." },
                    { 11, 1, "https://picsum.photos/640/480/?image=13", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(5329), "Deserunt magnam et modi necessitatibus sit. Sequi aut explicabo temporibus eum ab nobis vel. Ducimus rem nemo necessitatibus magni sapiente. Corporis doloremque quas ea. Voluptates eos et et sit. Sapiente repellat animi eveniet eum quasi ut qui fugiat et.", 0, 1, "9964410138269", 47.218542880014770m, 1995, 1, 0, "Officia laudantium culpa." },
                    { 12, 2, "https://picsum.photos/640/480/?image=636", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(5733), "Tempora doloribus vel architecto. Illum officiis omnis rerum ut ut unde consequuntur. Iure beatae debitis a eos quibusdam nulla.", 0, 2, "7416396742135", 22.930477146492575m, 2008, 2, 0, "Adipisci iure omnis." },
                    { 13, 3, "https://picsum.photos/640/480/?image=635", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(6042), "Laudantium totam beatae non. Et in unde sed molestias qui dolores qui. Rem et tempore iure iure eum. Pariatur adipisci earum neque. Ut non praesentium recusandae.", 0, 3, "3225324698512", 47.156556882968420m, 1989, 3, 0, "Non qui unde." },
                    { 14, 4, "https://picsum.photos/640/480/?image=822", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(6395), "Totam neque laboriosam aut aperiam et. Dolores consequatur non sapiente consectetur. Sit dolor officia. Eveniet sit sit dicta et. Iste dolore explicabo voluptatem quaerat totam. Voluptatem ex quis aperiam totam dolorem.", 0, 4, "8457022483045", 44.745061630264430m, 2016, 4, 0, "Rem eligendi necessitatibus." },
                    { 15, 5, "https://picsum.photos/640/480/?image=807", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(6775), "Qui repellendus natus itaque aliquid perferendis. Saepe non id ut inventore porro perferendis cumque. Vel magnam neque vel qui aut nobis pariatur quasi. Et officia ab voluptas amet ut eligendi veritatis iusto.", 0, 5, "1854063224960", 13.268692266786815m, 1988, 5, 0, "Nihil asperiores dolorem." },
                    { 16, 6, "https://picsum.photos/640/480/?image=997", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(7097), "Quisquam aut quo et quos excepturi beatae. Rerum esse commodi commodi et culpa mollitia doloribus quibusdam. Nesciunt velit rem et quam ea odit ipsum possimus. Voluptatum quo ad a neque deleniti. Alias ratione quo et quos provident quas quia.", 0, 6, "8160155804310", 35.768636579517575m, 1996, 1, 0, "Sunt laborum repudiandae." },
                    { 17, 7, "https://picsum.photos/640/480/?image=175", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(7493), "Quia qui ea velit ipsum. Mollitia voluptas vitae sint nam libero ut voluptatum similique. Quas eos deserunt vel. Saepe adipisci sed quo quis autem voluptatem autem tenetur animi. At dolores ratione nihil est in eos ullam.", 0, 7, "9771761411213", 43.762484816258045m, 1988, 2, 0, "Aliquid omnis voluptatem." },
                    { 18, 8, "https://picsum.photos/640/480/?image=164", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(7929), "Quasi minima ab consequuntur voluptatem non vel fugiat sit. Quas aut minima exercitationem qui voluptatem nesciunt eaque dolor. Ut ex sed libero. Esse in asperiores distinctio et possimus vero eaque.", 0, 8, "0276688831261", 45.695622486851915m, 1982, 3, 0, "Voluptatum veniam rerum." },
                    { 19, 9, "https://picsum.photos/640/480/?image=92", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(8310), "Amet error porro. Vel molestiae ut. Qui ipsum totam odit est. Numquam quasi odit. Omnis velit tenetur suscipit molestiae et. Ab unde excepturi quo tenetur suscipit quod pariatur est at.", 0, 9, "4563194016197", 36.042169952319080m, 2019, 4, 0, "Et eaque quia." },
                    { 20, 10, "https://picsum.photos/640/480/?image=907", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(8712), "Pariatur quidem voluptatum quia. Aut reprehenderit rerum et quo. Aliquam officiis numquam porro natus totam ratione quis. Deleniti nemo autem animi consequatur. Laudantium qui repudiandae.", 0, 10, "0411608059350", 12.246883724465465m, 1997, 5, 0, "Quibusdam non et." },
                    { 21, 1, "https://picsum.photos/640/480/?image=792", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(9017), "Ut laudantium porro sed ducimus et perspiciatis nulla debitis enim. Esse similique est voluptas. Iste fugit incidunt non at. Rerum neque quasi porro rerum ratione quos. Sint voluptatibus deserunt pariatur cum natus facere delectus. Doloribus praesentium perferendis nesciunt quia id rerum reiciendis.", 0, 1, "1393786175512", 5.42902599574487015m, 2021, 1, 0, "Ullam sint necessitatibus." },
                    { 22, 2, "https://picsum.photos/640/480/?image=1076", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(9452), "Quisquam quae veniam laborum deserunt quam et facere voluptas. Quod molestiae amet id provident. Natus voluptatem qui fugit non qui ut ipsa velit. Sapiente voluptatibus veritatis distinctio sapiente vel totam inventore quaerat.", 0, 2, "0037369237198", 26.51159213693420m, 2006, 2, 0, "Qui aliquid adipisci." },
                    { 23, 3, "https://picsum.photos/640/480/?image=392", new DateTime(2025, 11, 27, 18, 34, 38, 14, DateTimeKind.Local).AddTicks(9824), "Doloribus beatae labore esse omnis praesentium voluptatem est dolor voluptate. Sapiente magni deleniti totam temporibus et unde temporibus quos voluptatem. Et ut quasi necessitatibus ut quas.", 0, 3, "4805312979084", 14.798862230870345m, 2013, 3, 0, "Similique autem debitis." },
                    { 24, 4, "https://picsum.photos/640/480/?image=916", new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(142), "Aut dolor unde voluptas laudantium distinctio debitis. Qui aut nisi accusamus corrupti possimus velit. Quia consequatur est ut non. Doloribus suscipit ut saepe magni et. Eligendi quam et architecto blanditiis. Quo voluptatem possimus aspernatur et veniam.", 0, 4, "7585146076452", 18.684130210282355m, 2017, 4, 0, "Aspernatur recusandae nulla." },
                    { 25, 5, "https://picsum.photos/640/480/?image=565", new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(577), "Architecto sit possimus omnis odio quibusdam aperiam. Corrupti doloribus similique enim repellat. Voluptatum rerum neque est ea corrupti non repellendus. Vitae earum iure tempora voluptatem sapiente sint. Ut non quia.", 0, 5, "2572133358023", 12.160101962350355m, 1986, 5, 0, "Provident autem non." },
                    { 26, 6, "https://picsum.photos/640/480/?image=722", new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(894), "Alias nostrum dolorum. Est illo similique aut nemo similique aut animi. Officiis voluptatum non dolorem rerum et veritatis fugit. Magnam omnis eaque id.", 0, 6, "8033265419913", 8.0968439756412275m, 2004, 1, 0, "Eum qui harum." },
                    { 27, 7, "https://picsum.photos/640/480/?image=370", new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(1237), "Laudantium facilis nobis ut quam maxime. Quia delectus consequatur eaque vero quidem officiis amet et. Non minima non perferendis exercitationem possimus iste. Veritatis eius qui quis fuga neque veniam voluptas deserunt enim. Iure nihil tenetur perspiciatis. Quaerat deleniti enim aut quasi totam autem aut ad itaque.", 0, 7, "0674181935200", 34.101215612190410m, 1977, 2, 0, "Est quos doloremque." },
                    { 28, 8, "https://picsum.photos/640/480/?image=170", new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(1743), "Magni reiciendis id. Possimus vel dignissimos tempore non. Molestiae nihil perferendis est veritatis mollitia consequuntur. Aut voluptas quaerat cupiditate. Sit nobis modi eos nam consequuntur illo. Consectetur voluptates neque aut quia hic.", 0, 8, "3634497040651", 45.029076237710690m, 1995, 3, 0, "Possimus sit ipsa." },
                    { 29, 9, "https://picsum.photos/640/480/?image=57", new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(2134), "Quisquam rerum provident cum dolor unde. Ipsum labore autem pariatur aut itaque est quod quos placeat. Et omnis eum et amet velit atque beatae delectus neque. Est enim nemo velit quod incidunt placeat. Cum nam et explicabo.", 0, 9, "5871765137707", 29.951923403400890m, 1983, 4, 0, "Aut et rerum." },
                    { 30, 10, "https://picsum.photos/640/480/?image=43", new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(2533), "Quo et unde occaecati perspiciatis nobis velit. Doloribus aliquid architecto numquam eveniet praesentium. Veritatis deleniti voluptatem quo. Praesentium perferendis sequi earum sint aliquam. Amet et exercitationem aut.", 0, 10, "4933931604015", 35.386979987559380m, 2016, 5, 0, "Quibusdam qui suscipit." }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "Created", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 27, 18, 34, 38, 18, DateTimeKind.Local).AddTicks(9105), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 23.3303066870804520m, 1 },
                    { 2, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6498), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 161.523206113615660m, 6 },
                    { 3, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6644), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 149.864818463039010m, 2 },
                    { 4, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6681), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 53.752007239382790m, 6 },
                    { 5, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6707), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 13.9540681307921590m, 3 },
                    { 6, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6733), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, 47.067302901794770m, 8 },
                    { 7, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6758), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 78.184362122874950m, 9 },
                    { 8, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6783), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 78.163453204633480m, 6 },
                    { 9, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6808), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, 127.904181297823940m, 6 },
                    { 10, new DateTime(2025, 11, 27, 18, 34, 38, 19, DateTimeKind.Local).AddTicks(6831), new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 85.287701536569530m, 8 }
                });

            migrationBuilder.InsertData(
                table: "Wishlists",
                columns: new[] { "Id", "Created", "Name", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 11, 27, 18, 34, 38, 39, DateTimeKind.Local).AddTicks(8677), "quasi Collection", 1 },
                    { 2, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2400), "excepturi Collection", 8 },
                    { 3, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2520), "dolorem Collection", 8 },
                    { 4, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2568), "id Collection", 2 },
                    { 5, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2592), "quas Collection", 3 },
                    { 6, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2613), "iure Collection", 3 },
                    { 7, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2635), "voluptatem Collection", 3 },
                    { 8, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2658), "quod Collection", 2 },
                    { 9, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2677), "rerum Collection", 2 },
                    { 10, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(2697), "ea Collection", 9 }
                });

            migrationBuilder.InsertData(
                table: "BookGenre",
                columns: new[] { "Id", "BookId", "Created", "GenreId", "IsPrimary" },
                values: new object[,]
                {
                    { 1, 26, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5093), 1, false },
                    { 2, 26, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5121), 2, false },
                    { 3, 26, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5125), 3, false },
                    { 4, 7, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5150), 1, false },
                    { 5, 7, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5154), 2, false },
                    { 6, 7, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5162), 3, false },
                    { 7, 28, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5257), 1, false },
                    { 8, 28, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5262), 2, false },
                    { 9, 28, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5265), 3, false },
                    { 10, 30, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5284), 1, false },
                    { 11, 30, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5287), 2, false },
                    { 12, 18, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5302), 1, false },
                    { 13, 2, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5317), 1, false },
                    { 14, 2, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5320), 2, false },
                    { 15, 12, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5337), 1, false },
                    { 16, 12, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5341), 2, false },
                    { 17, 12, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5344), 3, false },
                    { 18, 15, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5361), 1, false },
                    { 19, 15, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5365), 2, false },
                    { 20, 20, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5381), 1, false },
                    { 21, 20, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5384), 2, false },
                    { 22, 20, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5388), 3, false },
                    { 23, 25, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5403), 1, false },
                    { 24, 22, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5417), 1, false },
                    { 25, 11, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5433), 1, false },
                    { 26, 11, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5437), 2, false },
                    { 27, 14, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5452), 1, false },
                    { 28, 14, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5456), 2, false },
                    { 29, 16, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5471), 1, false },
                    { 30, 16, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5475), 2, false },
                    { 31, 6, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5489), 1, false },
                    { 32, 6, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5559), 2, false },
                    { 33, 6, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5563), 3, false },
                    { 34, 5, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5583), 1, false },
                    { 35, 27, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5599), 1, false },
                    { 36, 27, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5603), 2, false },
                    { 37, 27, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5607), 3, false },
                    { 38, 4, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5622), 1, false },
                    { 39, 4, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5625), 2, false },
                    { 40, 4, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5629), 3, false },
                    { 41, 29, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5644), 1, false },
                    { 42, 29, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5647), 2, false },
                    { 43, 29, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5651), 3, false },
                    { 44, 21, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5665), 1, false },
                    { 45, 13, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5680), 1, false },
                    { 46, 13, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5683), 2, false },
                    { 47, 13, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5687), 3, false },
                    { 48, 1, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5702), 1, false },
                    { 49, 1, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5705), 2, false },
                    { 50, 1, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5709), 3, false },
                    { 51, 17, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5724), 1, false },
                    { 52, 17, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5728), 2, false },
                    { 53, 17, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5731), 3, false },
                    { 54, 24, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5746), 1, false },
                    { 55, 3, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5760), 1, false },
                    { 56, 3, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5764), 2, false },
                    { 57, 3, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5767), 3, false },
                    { 58, 19, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5782), 1, false },
                    { 59, 19, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5785), 2, false },
                    { 60, 23, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5800), 1, false },
                    { 61, 23, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5803), 2, false },
                    { 62, 23, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5850), 3, false },
                    { 63, 8, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5868), 1, false },
                    { 64, 8, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5872), 2, false },
                    { 65, 8, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5875), 3, false },
                    { 66, 9, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5892), 1, false },
                    { 67, 9, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5895), 2, false },
                    { 68, 10, new DateTime(2025, 11, 27, 18, 34, 38, 15, DateTimeKind.Local).AddTicks(5910), 1, false }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "BookId", "Created", "OrderId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 3, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(5046), 1, 3, 17.778481718980925m },
                    { 2, 25, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(7890), 8, 1, 23.403265587241975m },
                    { 3, 16, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(7992), 3, 1, 14.678511081579375m },
                    { 4, 1, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8022), 3, 1, 23.520793339014425m },
                    { 5, 27, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8044), 2, 3, 13.971626595115125m },
                    { 6, 16, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8067), 2, 2, 22.687637029535900m },
                    { 7, 19, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8089), 6, 3, 23.697068499725800m },
                    { 8, 8, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8111), 4, 3, 10.263654843561200m },
                    { 9, 15, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8134), 6, 1, 24.269471228713850m },
                    { 10, 15, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8155), 1, 2, 17.161510664579225m },
                    { 11, 14, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8175), 8, 1, 12.076012847049175m },
                    { 12, 9, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8195), 7, 2, 26.317016913703175m },
                    { 13, 26, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8216), 2, 2, 20.395835363490425m },
                    { 14, 15, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8236), 5, 1, 18.429097080803050m },
                    { 15, 3, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8255), 8, 3, 9.423555896814700m },
                    { 16, 13, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8275), 1, 2, 5.3739781213803125m },
                    { 17, 1, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8296), 9, 3, 23.264741249505775m },
                    { 18, 11, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8317), 8, 3, 22.77947384062200m },
                    { 19, 12, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8338), 5, 2, 21.311363359592550m },
                    { 20, 3, new DateTime(2025, 11, 27, 18, 34, 38, 34, DateTimeKind.Local).AddTicks(8359), 3, 1, 12.142404644816375m }
                });

            migrationBuilder.InsertData(
                table: "Ratings",
                columns: new[] { "Id", "BookId", "Comment", "Created", "Score", "UserId" },
                values: new object[,]
                {
                    { 1, 3, "Excepturi quibusdam dolorem dolorem id quaerat.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(2419), 4, 1 },
                    { 2, 7, "Numquam voluptatem dolores quod adipisci rerum.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(4730), 2, 6 },
                    { 3, 11, "Non ea impedit culpa dolorum minus.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(4947), 1, 9 },
                    { 4, 12, "Nobis non sint atque magnam assumenda.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5025), 2, 8 },
                    { 5, 15, "Corrupti quo qui enim veniam quidem.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5090), 3, 1 },
                    { 6, 12, "Quia at facilis et odio dolores.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5152), 5, 3 },
                    { 7, 17, "Et non dolor explicabo quam laboriosam.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5213), 4, 1 },
                    { 8, 25, "Accusamus qui assumenda commodi id quo.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5294), 1, 1 },
                    { 9, 12, "Et quaerat architecto quasi quis magnam.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5357), 4, 5 },
                    { 10, 18, "Animi quasi assumenda voluptatem blanditiis porro.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5413), 3, 9 },
                    { 11, 29, "Enim reprehenderit exercitationem aut aliquam laudantium.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5470), 3, 1 },
                    { 12, 13, "Dicta vel fugit recusandae dolor et.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5530), 4, 7 },
                    { 13, 12, "Quidem asperiores facilis molestiae numquam nulla.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5588), 2, 9 },
                    { 14, 13, "Magnam pariatur ad illo corporis et.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5646), 4, 8 },
                    { 15, 6, "Ex ut consequatur laborum blanditiis eos.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5706), 5, 2 },
                    { 16, 24, "Et libero saepe cumque ipsum beatae.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5781), 4, 7 },
                    { 17, 13, "Voluptates nisi quia ducimus ipsam voluptas.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5839), 5, 5 },
                    { 18, 11, "Commodi aperiam molestias enim omnis aut.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5898), 3, 8 },
                    { 19, 15, "Enim voluptatem ut repellendus ipsam quam.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(5957), 5, 1 },
                    { 20, 11, "At unde cum velit laborum aut.", new DateTime(2025, 11, 27, 18, 34, 38, 37, DateTimeKind.Local).AddTicks(6012), 4, 1 }
                });

            migrationBuilder.InsertData(
                table: "WishlistItems",
                columns: new[] { "Id", "BookId", "Created", "WishlistId" },
                values: new object[,]
                {
                    { 1, 19, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4837), 1 },
                    { 2, 6, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4850), 1 },
                    { 3, 27, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4854), 3 },
                    { 4, 21, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4858), 3 },
                    { 5, 15, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4861), 4 },
                    { 6, 26, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4864), 2 },
                    { 7, 11, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4867), 2 },
                    { 8, 10, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4871), 1 },
                    { 9, 27, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4874), 1 },
                    { 10, 21, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4877), 8 },
                    { 11, 6, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4880), 7 },
                    { 12, 11, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4884), 9 },
                    { 13, 9, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4887), 5 },
                    { 14, 18, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4890), 3 },
                    { 15, 25, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4893), 4 },
                    { 16, 5, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4896), 6 },
                    { 17, 2, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4899), 4 },
                    { 18, 19, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4902), 8 },
                    { 19, 6, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4906), 8 },
                    { 20, 5, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4909), 7 },
                    { 21, 30, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4912), 2 },
                    { 22, 1, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4915), 5 },
                    { 23, 29, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4918), 2 },
                    { 24, 23, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4921), 9 },
                    { 25, 10, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4924), 8 },
                    { 26, 24, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4928), 1 },
                    { 27, 21, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4931), 5 },
                    { 28, 12, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4934), 10 },
                    { 29, 15, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4937), 2 },
                    { 30, 19, new DateTime(2025, 11, 27, 18, 34, 38, 40, DateTimeKind.Local).AddTicks(4940), 5 }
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
