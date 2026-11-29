using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Country",
                table: "League",
                newName: "Region");

            migrationBuilder.InsertData(
                table: "Arena",
                columns: new[] { "Id", "Capacity", "City", "Country", "Name" },
                values: new object[,]
                {
                    { 1, 19250, "Athens", "Greece", "Telekom Center Athens" },
                    { 2, 20200, "Belgrade", "Serbia", "Belgrade Arena" },
                    { 3, 15600, "Valencia", "Spain", "Roig Arena" }
                });

            migrationBuilder.InsertData(
                table: "Club",
                columns: new[] { "Id", "City", "Country", "Name" },
                values: new object[,]
                {
                    { 1, "Athens", "Greece", "Panathinaikos" },
                    { 2, "Belgrade", "Serbia", "Partizan" },
                    { 3, "Belgrade", "Serbia", "Crvena Zvezda" },
                    { 4, "Valencia", "Spain", "Valencia" }
                });

            migrationBuilder.InsertData(
                table: "League",
                columns: new[] { "Id", "Name", "NumberOfClubs", "Region" },
                values: new object[] { 1, "Euroleague", 20, "Europe" });

            migrationBuilder.InsertData(
                table: "Season",
                columns: new[] { "Id", "LeagueId", "Period" },
                values: new object[] { 1, 1, "2026/2027" });

            migrationBuilder.InsertData(
                table: "Game",
                columns: new[] { "Id", "ArenaId", "Attendance", "AwayClubId", "AwayClubScore", "DateTime", "HomeClubId", "HomeClubScore", "SeasonId" },
                values: new object[,]
                {
                    { 1, 2, 20073, 1, 72, new DateTime(2026, 10, 13, 20, 30, 0, 0, DateTimeKind.Unspecified), 2, 55, 1 },
                    { 2, 2, 13956, 4, 76, new DateTime(2026, 11, 17, 20, 45, 0, 0, DateTimeKind.Unspecified), 2, 64, 1 },
                    { 3, 2, 19102, 3, 82, new DateTime(2026, 10, 22, 20, 45, 0, 0, DateTimeKind.Unspecified), 2, 85, 1 },
                    { 4, 3, 14310, 1, 86, new DateTime(2026, 11, 24, 20, 30, 0, 0, DateTimeKind.Unspecified), 4, 83, 1 }
                });

            migrationBuilder.InsertData(
                table: "Participations",
                columns: new[] { "ClubId", "SeasonId", "Losses", "Wins" },
                values: new object[,]
                {
                    { 1, 1, 0, 2 },
                    { 2, 1, 2, 1 },
                    { 3, 1, 1, 0 },
                    { 4, 1, 1, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Arena",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Game",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Participations",
                keyColumns: new[] { "ClubId", "SeasonId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "Participations",
                keyColumns: new[] { "ClubId", "SeasonId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "Participations",
                keyColumns: new[] { "ClubId", "SeasonId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "Participations",
                keyColumns: new[] { "ClubId", "SeasonId" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "Arena",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Arena",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Club",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Club",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Club",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Club",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Season",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "League",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.RenameColumn(
                name: "Region",
                table: "League",
                newName: "Country");
        }
    }
}
