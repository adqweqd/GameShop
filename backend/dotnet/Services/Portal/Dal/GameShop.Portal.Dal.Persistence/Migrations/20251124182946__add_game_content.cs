using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace GameShop.Portal.Dal.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class _add_game_content : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "game_localization",
                schema: "portal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    game_id = table.Column<int>(type: "integer", nullable: false),
                    language_name = table.Column<string>(type: "text", nullable: false),
                    ui = table.Column<bool>(type: "boolean", nullable: false),
                    audio = table.Column<bool>(type: "boolean", nullable: false),
                    subtitles = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_localization", x => x.id);
                    table.ForeignKey(
                        name: "FK_game_localization_game_game_id",
                        column: x => x.game_id,
                        principalSchema: "portal",
                        principalTable: "game",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "game_media",
                schema: "portal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    game_id = table.Column<int>(type: "integer", nullable: false),
                    url = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_media", x => x.id);
                    table.ForeignKey(
                        name: "FK_game_media_game_game_id",
                        column: x => x.game_id,
                        principalSchema: "portal",
                        principalTable: "game",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "system_requirement",
                schema: "portal",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    game_id = table.Column<int>(type: "integer", nullable: false),
                    min_os = table.Column<string>(type: "text", nullable: true),
                    min_cpu = table.Column<string>(type: "text", nullable: true),
                    min_ram = table.Column<string>(type: "text", nullable: true),
                    min_gpu = table.Column<string>(type: "text", nullable: true),
                    min_storage = table.Column<string>(type: "text", nullable: true),
                    rec_os = table.Column<string>(type: "text", nullable: true),
                    rec_cpu = table.Column<string>(type: "text", nullable: true),
                    rec_ram = table.Column<string>(type: "text", nullable: true),
                    rec_gpu = table.Column<string>(type: "text", nullable: true),
                    rec_storage = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_requirement", x => x.id);
                    table.ForeignKey(
                        name: "FK_system_requirement_game_game_id",
                        column: x => x.game_id,
                        principalSchema: "portal",
                        principalTable: "game",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_game_localization_game_id_language_name",
                schema: "portal",
                table: "game_localization",
                columns: new[] { "game_id", "language_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_game_media_game_id",
                schema: "portal",
                table: "game_media",
                column: "game_id");

            migrationBuilder.CreateIndex(
                name: "IX_system_requirement_game_id",
                schema: "portal",
                table: "system_requirement",
                column: "game_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "game_localization",
                schema: "portal");

            migrationBuilder.DropTable(
                name: "game_media",
                schema: "portal");

            migrationBuilder.DropTable(
                name: "system_requirement",
                schema: "portal");
        }
    }
}
