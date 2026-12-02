
namespace Application.Exceptions
{
    public class ArenaNotFoundException : NotFoundException
    {
        public ArenaNotFoundException(int id) : base("Arena not found", $"Arena with ID: {id} doesn't exist.")
        {
           
        }
    }
}
