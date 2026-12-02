
namespace Application.Exceptions
{
    public class SeasonNotFoundException : NotFoundException
    {
        public SeasonNotFoundException(int id) : base("Season not found", $"Season with ID: {id} doesn't exist.")
        {
        }
    }
}
