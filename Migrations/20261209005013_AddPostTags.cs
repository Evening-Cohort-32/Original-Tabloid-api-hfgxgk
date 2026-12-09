using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tabloid.Migrations
{
    /// <inheritdoc />
    public partial class AddPostTags : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Subject = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    AuthorUserId = table.Column<int>(type: "integer", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    PostId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_UserProfiles_AuthorUserId",
                        column: x => x.AuthorUserId,
                        principalTable: "UserProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Posts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "text", nullable: false),
                    HeaderImage = table.Column<string>(type: "text", nullable: true),
                    Content = table.Column<string>(type: "text", nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    PublicationDate = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AuthorUserId = table.Column<int>(type: "integer", nullable: false),
                    Approved = table.Column<bool>(type: "boolean", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Posts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Posts_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Posts_UserProfiles_AuthorUserId",
                        column: x => x.AuthorUserId,
                        principalTable: "UserProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PostTag",
                columns: table => new
                {
                    PostId = table.Column<int>(type: "integer", nullable: false),
                    TagId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PostTag", x => new { x.PostId, x.TagId });
                    table.ForeignKey(
                        name: "FK_PostTag_Posts_PostId",
                        column: x => x.PostId,
                        principalTable: "Posts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PostTag_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9ce89d88-75da-4a80-9b0d-3fe58582b8e2",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGrhfI4mBZva56dWiIH6e5aoYzp4br0nvhlnjTlbFvA2/K7Zp2hoXrMC9XF25MbDZw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a7d21fac-3b21-454a-a747-075f072d0cf3",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEItiHxDJxysLo9zWAHxykOlrrBr1ORX47Kgh+V5knrkSoBZQZHKShPSs9FniRaEZjA==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c806cfae-bda9-47c5-8473-dd52fd056a9b",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOuB5pKudNmvPXbrSL9SKMAmMmvPUpja4nnDkZVSUI8Td/gVh36hDwtVc6nppCoZNg==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d224a03d-bf0c-4a05-b728-e3521e45d74d",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIteo2VTekaOKR0QGbJ150017loJXMkjcZGZRpHV+AwUB26RZWGaV97I+4ekWdsr6w==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d8d76512-74f1-43bb-b1fd-87d3a8aa36df",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEApb09JP91/yxUlOT1JXWn/RoTP2wDYQz8ytHTTEjvextDq2a2JiyFjKn8GBGmAZRA==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEJHjkSoYGbjlO5L/OCvYW8QKouysb6MivDonkETKk9R3sZUMQe8sOjkXzA7IHVAwKA==");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Quote" },
                    { 2, "Ted Talk" }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "AuthorUserId", "Content", "CreationDate", "PostId", "Subject" },
                values: new object[,]
                {
                    { 1, 1, "Too bad im not readin em", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Thats a lot of words..." },
                    { 2, 2, "Every time it makes me laugh", new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Look at this Photograph" }
                });

            migrationBuilder.UpdateData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageLocation",
                value: null);

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "Id", "Approved", "AuthorUserId", "CategoryId", "Content", "HeaderImage", "PublicationDate", "Title" },
                values: new object[,]
                {
                    { 1, true, 6, 1, "All waters are one. This is a reach of the sea, flung like a net over the hill, and now drawn back to the sea.", "https://images.unsplash.com/photo-1760017346204-0dc0640b2181?fm=jpg&q=60&w=3000&auto=format&fit=crop&ixlib=rb-4.1.0&ixid=NHwxMjA3fDA%3D", new DateTime(2024, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "A Native Hill" },
                    { 2, true, 3, 1, "Even the sharpness in his eyes that I had noticed in his photograph now looked like a symptom of his illness. They were the eyes of a brooding misanthrope or a man haunted by obsessive thoughts. Nothing in his appearance reminded me of Tomoda.", "https://img.bgstatic.com/multiLang/web/605120c4719cc92a226e9ac6f3049631.jpg", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "The Story of Tomoda and Matsunaga" },
                    { 3, false, 5, 1, "Such precepts are too cruel, too cold. Rather than bow before them, how often have I cried out in anguish, wishing that I and the precepts could be united in a perfect, warm embrace!", null, new DateTime(2026, 5, 29, 0, 0, 0, 0, DateTimeKind.Unspecified), "Behind the Prison" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_AuthorUserId",
                table: "Comments",
                column: "AuthorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_AuthorUserId",
                table: "Posts",
                column: "AuthorUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_CategoryId",
                table: "Posts",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PostTag_TagId",
                table: "PostTag",
                column: "TagId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "PostTag");

            migrationBuilder.DropTable(
                name: "Posts");

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9ce89d88-75da-4a80-9b0d-3fe58582b8e2",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBLXVLioLrhrtCAX0INfxb6m89HifyCsRDp9rOa2o7y2BmmiEErLtgSWhHOh+BJ80g==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a7d21fac-3b21-454a-a747-075f072d0cf3",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEGCkv9JO14LYdCohpQ065dinE7DnDhGiWxhI6TNkbXCRo4hj1LIMJ64XGP+iWKQFdw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "c806cfae-bda9-47c5-8473-dd52fd056a9b",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPtgUdv3eXHPLu94gYmFIIH9HA1fYxqSnT2EVakde+KxDMDQ/x9tmxfd23ytnFqxwg==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d224a03d-bf0c-4a05-b728-e3521e45d74d",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEMouuJuKhEs0YzbVMpWtv8ODZzoDJwfgWsz3hBkyegquLtFsWmY+vW/2804CDnqqUA==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "d8d76512-74f1-43bb-b1fd-87d3a8aa36df",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEK/ul+4gZNuzmsKFzkKz087aFu7MZo9jYFCieXvu+OnvoEgPKbXeYTZkbUWir48EzA==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "dbc40bc6-0829-4ac5-a3ed-180f5e916a5f",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEN/dvxsLqZuz2DcPPZkYAQbQztAY645TRSBKcuWQ5FBVUd0g5P/YCf3LMWqBX8AdAA==");

            migrationBuilder.UpdateData(
                table: "UserProfiles",
                keyColumn: "Id",
                keyValue: 5,
                column: "ImageLocation",
                value: "https://robohash.org/quiundedignissimos.png?size=150x150&set=set1");
        }
    }
}
