
namespace Application.Exceptions
{
    public class AuthException : Exception
    {
        public AuthException() : base("Invalid username or password.")
        {

        }
    }
}
