using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CorrectParticipationTableName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Participations_Club_ClubId",
                table: "Participations");

            migrationBuilder.DropForeignKey(
                name: "FK_Participations_Season_SeasonId",
                table: "Participations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Participations",
                table: "Participations");

            migrationBuilder.RenameTable(
                name: "Participations",
                newName: "Participation");

            migrationBuilder.RenameIndex(
                name: "IX_Participations_ClubId",
                table: "Participation",
                newName: "IX_Participation_ClubId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Participation",
                table: "Participation",
                columns: new[] { "SeasonId", "ClubId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Participation_Club_ClubId",
                table: "Participation",
                column: "ClubId",
                principalTable: "Club",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Participation_Season_SeasonId",
                table: "Participation",
                column: "SeasonId",
                principalTable: "Season",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Participation_Club_ClubId",
                table: "Participation");

            migrationBuilder.DropForeignKey(
                name: "FK_Participation_Season_SeasonId",
                table: "Participation");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Participation",
                table: "Participation");

            migrationBuilder.RenameTable(
                name: "Participation",
                newName: "Participations");

            migrationBuilder.RenameIndex(
                name: "IX_Participation_ClubId",
                table: "Participations",
                newName: "IX_Participations_ClubId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Participations",
                table: "Participations",
                columns: new[] { "SeasonId", "ClubId" });

            migrationBuilder.AddForeignKey(
                name: "FK_Participations_Club_ClubId",
                table: "Participations",
                column: "ClubId",
                principalTable: "Club",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Participations_Season_SeasonId",
                table: "Participations",
                column: "SeasonId",
                principalTable: "Season",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
