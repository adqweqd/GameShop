using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GameShop.Portal.Dal.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _update_entity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_game_localization_game_id_language_name",
                schema: "portal",
                table: "game_localization");

            migrationBuilder.DropIndex(
                name: "IX_comment_vote_comment_id_user_id",
                schema: "portal",
                table: "comment_vote");

            migrationBuilder.DropIndex(
                name: "IX_comment_game_id_created_dt",
                schema: "portal",
                table: "comment");

            migrationBuilder.DropIndex(
                name: "IX_comment_game_id_likes_count",
                schema: "portal",
                table: "comment");

            migrationBuilder.RenameColumn(
                name: "rating",
                schema: "portal",
                table: "comment",
                newName: "parent_id");

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                schema: "portal",
                table: "game_key",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AddColumn<string>(
                name: "image_uri",
                schema: "portal",
                table: "game",
                type: "text",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_game_localization_game_id_language_name",
                schema: "portal",
                table: "game_localization",
                columns: new[] { "game_id", "language_name" });

            migrationBuilder.CreateIndex(
                name: "IX_game_discount_percent",
                schema: "portal",
                table: "game",
                column: "discount_percent",
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_game_name",
                schema: "portal",
                table: "game",
                column: "name",
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_game_price",
                schema: "portal",
                table: "game",
                column: "price",
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_game_rating_avg",
                schema: "portal",
                table: "game",
                column: "rating_avg",
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_game_rating_count",
                schema: "portal",
                table: "game",
                column: "rating_count",
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_game_release_date",
                schema: "portal",
                table: "game",
                column: "release_date",
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_comment_vote_comment_id_user_id",
                schema: "portal",
                table: "comment_vote",
                columns: new[] { "comment_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "IX_comment_game_id_created_dt",
                schema: "portal",
                table: "comment",
                columns: new[] { "game_id", "created_dt" },
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_comment_game_id_likes_count",
                schema: "portal",
                table: "comment",
                columns: new[] { "game_id", "likes_count" },
                filter: "is_deleted = false");

            migrationBuilder.CreateIndex(
                name: "IX_comment_parent_id",
                schema: "portal",
                table: "comment",
                column: "parent_id");

            migrationBuilder.AddForeignKey(
                name: "FK_comment_comment_parent_id",
                schema: "portal",
                table: "comment",
                column: "parent_id",
                principalSchema: "portal",
                principalTable: "comment",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_comment_comment_parent_id",
                schema: "portal",
                table: "comment");

            migrationBuilder.DropIndex(
                name: "IX_game_localization_game_id_language_name",
                schema: "portal",
                table: "game_localization");

            migrationBuilder.DropIndex(
                name: "IX_game_discount_percent",
                schema: "portal",
                table: "game");

            migrationBuilder.DropIndex(
                name: "IX_game_name",
                schema: "portal",
                table: "game");

            migrationBuilder.DropIndex(
                name: "IX_game_price",
                schema: "portal",
                table: "game");

            migrationBuilder.DropIndex(
                name: "IX_game_rating_avg",
                schema: "portal",
                table: "game");

            migrationBuilder.DropIndex(
                name: "IX_game_rating_count",
                schema: "portal",
                table: "game");

            migrationBuilder.DropIndex(
                name: "IX_game_release_date",
                schema: "portal",
                table: "game");

            migrationBuilder.DropIndex(
                name: "IX_comment_vote_comment_id_user_id",
                schema: "portal",
                table: "comment_vote");

            migrationBuilder.DropIndex(
                name: "IX_comment_game_id_created_dt",
                schema: "portal",
                table: "comment");

            migrationBuilder.DropIndex(
                name: "IX_comment_game_id_likes_count",
                schema: "portal",
                table: "comment");

            migrationBuilder.DropIndex(
                name: "IX_comment_parent_id",
                schema: "portal",
                table: "comment");

            migrationBuilder.DropColumn(
                name: "xmin",
                schema: "portal",
                table: "game_key");

            migrationBuilder.DropColumn(
                name: "image_uri",
                schema: "portal",
                table: "game");

            migrationBuilder.RenameColumn(
                name: "parent_id",
                schema: "portal",
                table: "comment",
                newName: "rating");

            migrationBuilder.CreateIndex(
                name: "IX_game_localization_game_id_language_name",
                schema: "portal",
                table: "game_localization",
                columns: new[] { "game_id", "language_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_comment_vote_comment_id_user_id",
                schema: "portal",
                table: "comment_vote",
                columns: new[] { "comment_id", "user_id" },
                unique: true);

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
        }
    }
}
