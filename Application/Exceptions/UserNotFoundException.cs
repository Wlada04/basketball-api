
namespace Application.Exceptions
{
    public class UserNotFoundException : NotFoundException
    {
        public UserNotFoundException(String username) : base("User not found", $"User with username: {username} doesn't exist.")
        {
        }
    }
}
