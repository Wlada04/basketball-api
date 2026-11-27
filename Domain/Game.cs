using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class Game
    {
        public int Id { get; set; }
        public int HomeClubScore { get; set; }
        public int AwayClubScore { get; set; }
        public DateTime DateTime { get; set; }
        public int Attendance { get; set; }
        public int HomeClubId { get; set; }
        public Club HomeClub { get; set; }
        public int AwayClubId { get; set; }
        public Club AwayClub { get; set; }
        public int ArenaId { get; set; }
        public Arena Arena { get; set; }
        public int SeasonId { get; set; }
        public Season Season { get; set; }
    }
}
