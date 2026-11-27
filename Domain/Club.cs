using System.ComponentModel.DataAnnotations;

namespace Domain
{
    public class Club
    {
        public int Id { get; set; }
        public String Name { get; set; } = String.Empty;
        public String Country { get; set; } = String.Empty;
        public String City { get; set; } = String.Empty;
        public List<Game> HomeGames { get; set; } = new();
        public List<Game> AwayGames { get; set; } = new();
        public List<Participation> Participations { get; set; } = new();

    }
}
