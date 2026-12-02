
namespace Application.Exceptions
{
    public class GameNotFoundException : NotFoundException
    {
        public GameNotFoundException(int id) : base("Game not found", $"Game with ID: {id} doesn't exist.")
        {
        }
    }
}
