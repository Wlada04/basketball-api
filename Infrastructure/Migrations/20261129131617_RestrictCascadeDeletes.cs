using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RestrictCascadeDeletes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Game_Arena_ArenaId",
                table: "Game");

            migrationBuilder.DropForeignKey(
                name: "FK_Game_Season_SeasonId",
                table: "Game");

            migrationBuilder.DropForeignKey(
                name: "FK_Season_League_LeagueId",
                table: "Season");

            migrationBuilder.AddForeignKey(
                name: "FK_Game_Arena_ArenaId",
                table: "Game",
                column: "ArenaId",
                principalTable: "Arena",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Game_Season_SeasonId",
                table: "Game",
                column: "SeasonId",
                principalTable: "Season",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Season_League_LeagueId",
                table: "Season",
                column: "LeagueId",
                principalTable: "League",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Game_Arena_ArenaId",
                table: "Game");

            migrationBuilder.DropForeignKey(
                name: "FK_Game_Season_SeasonId",
                table: "Game");

            migrationBuilder.DropForeignKey(
                name: "FK_Season_League_LeagueId",
                table: "Season");

            migrationBuilder.AddForeignKey(
                name: "FK_Game_Arena_ArenaId",
                table: "Game",
                column: "ArenaId",
                principalTable: "Arena",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Game_Season_SeasonId",
                table: "Game",
                column: "SeasonId",
                principalTable: "Season",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Season_League_LeagueId",
                table: "Season",
                column: "LeagueId",
                principalTable: "League",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
