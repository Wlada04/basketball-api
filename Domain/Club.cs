
namespace Domain
{
    public class Club
    {
        public int Id { get; set; }
        public required String Name { get; set; } 
        public required String Country { get; set; } 
        public required String City { get; set; } 
        public List<Game> HomeGames { get; set; } = [];
        public List<Game> AwayGames { get; set; } = [];
        public List<Participation> Participations { get; set; } = [];

    }
}
