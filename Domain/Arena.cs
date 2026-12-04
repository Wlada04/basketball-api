
namespace Domain
{
    public class Arena
    {
        public int Id { get; set; }
        public required String Name { get; set; } 
        public required String Country { get; set; } 
        public required String City { get; set; } 
        public required int Capacity { get; set; }
        public List<Game> Games { get; set; } = [];
    }
}
