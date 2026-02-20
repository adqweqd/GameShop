using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GameShop.Portal.Dal.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _add_user_functional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_order_item_game_key_game_key_id",
                schema: "portal",
                table: "order_item");

            migrationBuilder.CreateTable(
                name: "cart",
                schema: "portal",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cart", x => x.user_id);
                    table.ForeignKey(
                        name: "FK_cart_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "comment",
                schema: "portal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    game_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false),
                    deleted_dt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    deleted_reason = table.Column<string>(type: "text", nullable: true),
                    message = table.Column<string>(type: "text", nullable: true),
                    rating = table.Column<int>(type: "integer", nullable: true),
                    is_edited = table.Column<bool>(type: "boolean", nullable: false),
                    created_dt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_dt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    likes_count = table.Column<int>(type: "integer", nullable: false),
                    dislikes_count = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comment", x => x.id);
                    table.ForeignKey(
                        name: "FK_comment_game_game_id",
                        column: x => x.game_id,
                        principalSchema: "portal",
                        principalTable: "game",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_comment_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "notification",
                schema: "portal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    message = table.Column<string>(type: "text", nullable: false),
                    payload = table.Column<string>(type: "text", nullable: true),
                    is_read = table.Column<bool>(type: "boolean", nullable: false),
                    created_dt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification", x => x.id);
                    table.ForeignKey(
                        name: "FK_notification_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_game_library",
                schema: "portal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    game_id = table.Column<int>(type: "integer", nullable: false),
                    purchased_dt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_game_library", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_game_library_game_game_id",
                        column: x => x.game_id,
                        principalSchema: "portal",
                        principalTable: "game",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_user_game_library_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "cart_item",
                schema: "portal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cart_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    game_id = table.Column<int>(type: "integer", nullable: false),
                    price_snapshot = table.Column<decimal>(type: "numeric", nullable: false),
                    added_dt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_cart_item", x => x.id);
                    table.ForeignKey(
                        name: "FK_cart_item_cart_cart_user_id",
                        column: x => x.cart_user_id,
                        principalSchema: "portal",
                        principalTable: "cart",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_cart_item_game_game_id",
                        column: x => x.game_id,
                        principalSchema: "portal",
                        principalTable: "game",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "comment_vote",
                schema: "portal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    comment_id = table.Column<int>(type: "integer", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_like = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_comment_vote", x => x.id);
                    table.ForeignKey(
                        name: "FK_comment_vote_comment_comment_id",
                        column: x => x.comment_id,
                        principalSchema: "portal",
                        principalTable: "comment",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_comment_vote_users_user_id",
                        column: x => x.user_id,
                        principalSchema: "users",
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_cart_item_cart_user_id_game_id",
                schema: "portal",
                table: "cart_item",
                columns: new[] { "cart_user_id", "game_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_cart_item_game_id",
                schema: "portal",
                table: "cart_item",
                column: "game_id");

            migrationBuilder.CreateIndex(
                name: "IX_comment_game_id_created_dt",
                schema: "portal",
                table: "comment",
                columns: new[] { "game_id", "created_dt" });

            migrationBuilder.CreateIndex(
                name: "IX_comment_game_id_likes_count",
                schema: "portal",
                table: "comment",
                columns: new[] { "game_id", "likes_count" });

            migrationBuilder.CreateIndex(
                name: "IX_comment_user_id",
                schema: "portal",
                table: "comment",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_comment_vote_comment_id_user_id",
                schema: "portal",
                table: "comment_vote",
                columns: new[] { "comment_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_comment_vote_user_id",
                schema: "portal",
                table: "comment_vote",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_notification_user_id_is_read_created_dt",
                schema: "portal",
                table: "notification",
                columns: new[] { "user_id", "is_read", "created_dt" });

            migrationBuilder.CreateIndex(
                name: "IX_user_game_library_game_id",
                schema: "portal",
                table: "user_game_library",
                column: "game_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_game_library_user_id",
                schema: "portal",
                table: "user_game_library",
                column: "user_id");

            migrationBuilder.AddForeignKey(
                name: "FK_order_item_game_key_game_key_id",
                schema: "portal",
                table: "order_item",
                column: "game_key_id",
                principalSchema: "portal",
                principalTable: "game_key",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_order_item_game_key_game_key_id",
                schema: "portal",
                table: "order_item");

            migrationBuilder.DropTable(
                name: "cart_item",
                schema: "portal");

            migrationBuilder.DropTable(
                name: "comment_vote",
                schema: "portal");

            migrationBuilder.DropTable(
                name: "notification",
                schema: "portal");

            migrationBuilder.DropTable(
                name: "user_game_library",
                schema: "portal");

            migrationBuilder.DropTable(
                name: "cart",
                schema: "portal");

            migrationBuilder.DropTable(
                name: "comment",
                schema: "portal");

            migrationBuilder.AddForeignKey(
                name: "FK_order_item_game_key_game_key_id",
                schema: "portal",
                table: "order_item",
                column: "game_key_id",
                principalSchema: "portal",
                principalTable: "game_key",
                principalColumn: "id");
        }
    }
}
