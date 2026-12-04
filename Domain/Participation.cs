
namespace Domain
{
    public class Participation
    {
        public required int SeasonId { get; set; }
        public Season? Season { get; set; }
        public required int ClubId { get; set; }
        public Club? Club { get; set; }
        public required int Wins { get; set; }
        public required int Losses { get; set; }

    }
}
