
namespace Domain
{
    public class League
    {
        public int Id { get; set; }
        public required String Name { get; set; } 
        public required String Region { get; set; } 
        public required int MaxNumberOfClubs { get; set; }
        public List<Season> Seasons { get; set; } = [];
    }
}
