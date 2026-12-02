
namespace Application.Exceptions
{
    public class NotFoundException : Exception
    {
        public String Title { get; init; }

        public NotFoundException(String title, String message) : base(message)
        {
            this.Title = title;
        }
    }
}
