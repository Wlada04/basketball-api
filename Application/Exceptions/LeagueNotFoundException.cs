
namespace Application.Exceptions
{
    public class LeagueNotFoundException : NotFoundException
    {
        public LeagueNotFoundException(int id) : base("League not found", $"League with ID: {id} doesn't exist.")
        {
        }
    }
}
