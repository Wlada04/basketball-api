using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Domain;

namespace Infrastructure
{
    public class BasketballSeeder
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Arena>().HasData(
                new
                {
                    Id = 1,
                    Name = "Telekom Center Athens",
                    Country = "Greece",
                    City = "Athens",
                    Capacity = 19250
                },
                new
                { 
                    Id = 2,
                    Name = "Belgrade Arena",
                    Country = "Serbia",
                    City = "Belgrade",
                    Capacity = 20200
                },
                new
                {
                    Id = 3,
                    Name = "Roig Arena",
                    Country = "Spain",
                    City = "Valencia",
                    Capacity = 15600
                }
            );

            modelBuilder.Entity<Club>().HasData(
                new
                {
                    Id = 1,
                    Name = "Panathinaikos",
                    Country = "Greece",
                    City = "Athens"
                },
                new
                {
                    Id = 2,
                    Name = "Partizan",
                    Country = "Serbia",
                    City = "Belgrade"
                },
                new
                {
                    Id = 3,
                    Name = "Crvena Zvezda",
                    Country = "Serbia",
                    City = "Belgrade"
                },
                new
                {
                    Id = 4,
                    Name = "Valencia",
                    Country = "Spain",
                    City = "Valencia"
                }
            );

            modelBuilder.Entity<League>().HasData(
                new
                {
                    Id = 1,
                    Name = "Euroleague",
                    Region = "Europe",
                    MaxNumberOfClubs = 20,
                }
            );

            modelBuilder.Entity<Season>().HasData(
                new
                {
                    Id = 1,
                    Period = "2026/2027",
                    LeagueId = 1,
                }
            );


            modelBuilder.Entity<Game>().HasData(
                new
                {
                    Id = 1,
                    HomeClubScore = 55,
                    AwayClubScore = 72,
                    DateTime = new DateTime(2026, 10, 13, 20, 30,00),
                    Attendance = 20073,
                    HomeClubId = 2,
                    AwayClubId = 1,
                    ArenaId = 2,
                    SeasonId = 1
                },

                new
                {
                    Id = 2,
                    HomeClubScore = 64,
                    AwayClubScore = 76,
                    DateTime = new DateTime(2026, 11, 17, 20, 45, 00),
                    Attendance = 13956,
                    HomeClubId = 2,
                    AwayClubId = 4,
                    ArenaId = 2,
                    SeasonId = 1
                },

                new
                {
                    Id = 3,
                    HomeClubScore = 85,
                    AwayClubScore = 82,
                    DateTime = new DateTime(2026, 10, 22, 20, 45, 00),
                    Attendance = 19102,
                    HomeClubId = 2,
                    AwayClubId = 3,
                    ArenaId = 2,
                    SeasonId = 1
                },

                new
                {
                    Id = 4,
                    HomeClubScore = 83,
                    AwayClubScore = 86,
                    DateTime = new DateTime(2026, 11, 24, 20, 30, 00),
                    Attendance = 14310,
                    HomeClubId = 4,
                    AwayClubId = 1,
                    ArenaId = 3,
                    SeasonId = 1
                }

            );

            modelBuilder.Entity<Participation>().HasData(
                new
                {
                    SeasonId = 1,
                    ClubId = 1,
                    Wins = 2,
                    Losses = 0
                },
                new
                {
                    SeasonId = 1,
                    ClubId = 2,
                    Wins = 1,
                    Losses = 2
                },

                new
                {
                    SeasonId = 1,
                    ClubId = 3,
                    Wins = 0,
                    Losses = 1
                },

                new
                {
                    SeasonId = 1,
                    ClubId = 4,
                    Wins = 1,
                    Losses = 1
                }
            );
        }
    }
}
