
namespace Domain
{
    public class Season
    {
        public int Id { get; set; }
        public required String Period { get; set; } 
        public required int LeagueId { get; set; }
        public League? League { get; set; }
        public List<Game> Games { get; set; } = [];
        public List<Participation> Participations { get; set; } = [];

    }
}
