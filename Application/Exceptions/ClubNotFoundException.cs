
namespace Application.Exceptions
{
    public class ClubNotFoundException : NotFoundException
    {
        public ClubNotFoundException(int id) : base("Club not found", $"Club with ID: {id} doesn't exist.")
        {
        }
    }
}
