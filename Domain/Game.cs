
namespace Domain
{
    public class Game
    {
        public int Id { get; set; }
        public required int HomeClubScore { get; set; }
        public required int AwayClubScore { get; set; }
        public required DateTime DateTime { get; set; }
        public required int Attendance { get; set; }
        public required int HomeClubId { get; set; }
        public Club? HomeClub { get; set; }
        public required int AwayClubId { get; set; }
        public Club? AwayClub { get; set; }
        public required int ArenaId { get; set; }
        public Arena? Arena { get; set; }
        public required int SeasonId { get; set; }
        public Season? Season { get; set; }
    }
}
